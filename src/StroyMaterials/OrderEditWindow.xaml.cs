using System.Collections.ObjectModel;
using System.Windows;
using StroyMaterials.Data;
using StroyMaterials.Helpers;
using StroyMaterials.Models;
using Microsoft.EntityFrameworkCore;

namespace StroyMaterials;

// Строка состава заказа в форме
public class OrderItemRow
{
    public int ProductId { get; set; }
    public string Article { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }

    public string DisplayText => Article + " — " + ProductName + " × " + Quantity;
}

public partial class OrderEditWindow : Window
{
    private readonly int? orderId;
    private readonly ObservableCollection<OrderItemRow> items = new ObservableCollection<OrderItemRow>();

    public OrderEditWindow(int? orderId)
    {
        InitializeComponent();
        this.orderId = orderId;

        ItemsList.ItemsSource = items;
        LoadLists();

        if (orderId == null)
        {
            HeaderText.Text = "Добавление заказа";
            IdLabel.Visibility = Visibility.Collapsed;
            IdBox.Visibility = Visibility.Collapsed;
            OrderDatePicker.SelectedDate = DateTime.Today;
            DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(7);

            using var db = new StroyMaterialsContext();
            int lastCode = db.Orders.Any() ? db.Orders.Max(o => o.ReceiveCode) : 900;
            CodeBox.Text = (lastCode + 1).ToString();
        }
        else
        {
            HeaderText.Text = "Редактирование заказа";
            LoadOrder(orderId.Value);
        }
    }

    private void LoadLists()
    {
        using var db = new StroyMaterialsContext();
        ProductBox.ItemsSource = db.Products.OrderBy(p => p.Article).ToList();
        StatusBox.ItemsSource = db.OrderStatuses.ToList();
        PickupBox.ItemsSource = db.PickupPoints.OrderBy(p => p.PickupPointId).ToList();
        UserBox.ItemsSource = db.Users.OrderBy(u => u.FullName).ToList();
    }

    private void LoadOrder(int id)
    {
        using var db = new StroyMaterialsContext();
        var order = db.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .FirstOrDefault(o => o.OrderId == id);

        if (order == null)
        {
            MessageHelper.ShowError("Этот заказ уже удалён из базы данных. Список заказов будет обновлён.");
            Loaded += (s, e) => DialogResult = true;
            return;
        }

        IdBox.Text = order.OrderId.ToString();
        StatusBox.SelectedValue = order.StatusId;
        PickupBox.SelectedValue = order.PickupPointId;
        UserBox.SelectedValue = order.UserId;
        CodeBox.Text = order.ReceiveCode.ToString();
        OrderDatePicker.SelectedDate = order.OrderDate;
        DeliveryDatePicker.SelectedDate = order.DeliveryDate;

        foreach (var item in order.OrderItems)
        {
            items.Add(new OrderItemRow
            {
                ProductId = item.ProductId,
                Article = item.Product.Article,
                ProductName = item.Product.ProductName,
                Quantity = item.Quantity
            });
        }
    }

    private void AddItemButton_Click(object sender, RoutedEventArgs e)
    {
        var product = ProductBox.SelectedItem as Product;
        if (product == null)
        {
            MessageHelper.ShowWarning("Сначала выберите артикул товара в выпадающем списке.");
            return;
        }

        int quantity;
        if (!int.TryParse(QuantityBox.Text.Trim(), out quantity) || quantity <= 0)
        {
            MessageHelper.ShowWarning("Количество должно быть целым числом больше 0.");
            return;
        }

        // если такой товар уже есть в заказе - увеличиваем количество
        var existing = items.FirstOrDefault(i => i.ProductId == product.ProductId);
        if (existing != null)
        {
            items.Remove(existing);
            quantity += existing.Quantity;
        }

        items.Add(new OrderItemRow
        {
            ProductId = product.ProductId,
            Article = product.Article,
            ProductName = product.ProductName,
            Quantity = quantity
        });
        QuantityBox.Text = "1";
    }

    private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
    {
        var selected = ItemsList.SelectedItem as OrderItemRow;
        if (selected == null)
        {
            MessageHelper.ShowWarning("Выберите в списке товар, который нужно убрать из заказа.");
            return;
        }
        items.Remove(selected);
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var errors = new List<string>();

        if (items.Count == 0)
        {
            errors.Add("Добавьте в заказ хотя бы один товар (кнопка «Добавить»).");
        }
        if (StatusBox.SelectedValue == null)
        {
            errors.Add("Выберите статус заказа.");
        }
        if (PickupBox.SelectedValue == null)
        {
            errors.Add("Выберите адрес пункта выдачи.");
        }
        if (UserBox.SelectedValue == null)
        {
            errors.Add("Выберите клиента.");
        }

        int code;
        if (!int.TryParse(CodeBox.Text.Trim(), out code) || code <= 0)
        {
            errors.Add("Код для получения должен быть целым положительным числом.");
        }

        if (OrderDatePicker.SelectedDate == null)
        {
            errors.Add("Укажите дату заказа.");
        }
        if (DeliveryDatePicker.SelectedDate == null)
        {
            errors.Add("Укажите дату выдачи.");
        }
        if (OrderDatePicker.SelectedDate != null && DeliveryDatePicker.SelectedDate != null
            && DeliveryDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
        {
            errors.Add("Дата выдачи не может быть раньше даты заказа.");
        }

        if (errors.Count > 0)
        {
            MessageHelper.ShowError("Данные не сохранены. Исправьте ошибки:\n\n• " + string.Join("\n• ", errors));
            return;
        }

        try
        {
            using var db = new StroyMaterialsContext();

            Order order;
            if (orderId == null)
            {
                order = new Order();
                db.Orders.Add(order);
            }
            else
            {
                order = db.Orders.Include(o => o.OrderItems).FirstOrDefault(o => o.OrderId == orderId.Value);
                if (order == null)
                {
                    MessageHelper.ShowError("Редактируемый заказ был удалён. Закройте окно и обновите список.");
                    return;
                }
            }

            order.StatusId = (int)StatusBox.SelectedValue;
            order.PickupPointId = (int)PickupBox.SelectedValue;
            order.UserId = (int)UserBox.SelectedValue;
            order.ReceiveCode = code;
            order.OrderDate = OrderDatePicker.SelectedDate.Value;
            order.DeliveryDate = DeliveryDatePicker.SelectedDate.Value;

            // сравниваем старый состав с новым: удаляем лишнее, обновляем количество, добавляем новое
            var oldItems = order.OrderItems.ToList();
            foreach (var old in oldItems)
            {
                var row = items.FirstOrDefault(i => i.ProductId == old.ProductId);
                if (row == null)
                {
                    db.OrderItems.Remove(old);
                }
                else
                {
                    old.Quantity = row.Quantity;
                }
            }
            foreach (var row in items)
            {
                if (!oldItems.Any(o => o.ProductId == row.ProductId))
                {
                    order.OrderItems.Add(new OrderItem { ProductId = row.ProductId, Quantity = row.Quantity });
                }
            }

            db.SaveChanges();
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageHelper.ShowError("Не удалось сохранить заказ. Проверьте подключение к базе данных и повторите попытку.\n\n" + ex.Message);
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
