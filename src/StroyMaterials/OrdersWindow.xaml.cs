using System.Windows;
using System.Windows.Controls;
using StroyMaterials.Data;
using StroyMaterials.Helpers;
using StroyMaterials.Models;
using Microsoft.EntityFrameworkCore;

namespace StroyMaterials;

public partial class OrdersWindow : Window
{
    private bool editWindowOpened = false;

    // кнопка "Удалить" в строках видна только администратору
    public Visibility DeleteVisibility => Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

    public OrdersWindow()
    {
        InitializeComponent();
        DataContext = this;

        UserNameText.Text = Session.UserName;
        AddButton.Visibility = Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

        LoadOrders();
    }

    private void LoadOrders()
    {
        try
        {
            using var db = new StroyMaterialsContext();
            OrdersList.ItemsSource = db.Orders
                .Include(o => o.Status)
                .Include(o => o.PickupPoint)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .AsNoTracking()
                .OrderBy(o => o.OrderId)
                .ToList();
        }
        catch (Exception ex)
        {
            MessageHelper.ShowError("Не удалось загрузить заказы из базы данных.\n\n" + ex.Message);
        }
    }

    private void OpenEditWindow(int? orderId)
    {
        if (editWindowOpened)
        {
            MessageHelper.ShowWarning("Окно редактирования заказа уже открыто.");
            return;
        }

        editWindowOpened = true;
        var editWindow = new OrderEditWindow(orderId);
        editWindow.Owner = this;
        bool? saved = editWindow.ShowDialog();
        editWindowOpened = false;

        if (saved == true)
        {
            LoadOrders();
        }
    }

    private void OrdersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var order = OrdersList.SelectedItem as Order;
        if (order == null)
        {
            return;
        }

        // менеджер заказы только смотрит
        if (Session.IsAdmin)
        {
            OrdersList.SelectedItem = null;
            OpenEditWindow(order.OrderId);
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        OpenEditWindow(null);
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        int orderId = (int)((Button)sender).Tag;

        if (!MessageHelper.Confirm("Удалить заказ №" + orderId + " вместе с его составом? Это действие нельзя отменить."))
        {
            return;
        }

        try
        {
            using var db = new StroyMaterialsContext();
            var order = db.Orders.Include(o => o.OrderItems).FirstOrDefault(o => o.OrderId == orderId);
            if (order != null)
            {
                db.OrderItems.RemoveRange(order.OrderItems);
                db.Orders.Remove(order);
                db.SaveChanges();
            }
        }
        catch (Exception ex)
        {
            MessageHelper.ShowError("Не удалось удалить заказ.\n\n" + ex.Message);
        }

        LoadOrders();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
