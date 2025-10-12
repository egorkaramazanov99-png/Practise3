using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineStore
{
    public class OrderItem
    {
        public string Name { get; }
        public int Quantity { get; }
        public double UnitPrice { get; }
        public double TotalPrice => UnitPrice * Quantity;
        public OrderItem(string name, int quantity, double unitPrice)
        {
            Name = name;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }

    public enum OrderStatus
    {
        Created,
        Paid,
        Shipped,
        Completed,
        Cancelled
    }

    public class Order
    {
        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
        public  IPayment Payment { get; set; }
        public  IDelivery Delivery { get; set; }
        public  string CustomerEmail { get; set; }
        public  string CustomerPhone { get; set; }
        public OrderStatus Status { get; private set; } = OrderStatus.Created;
        public Guid Id { get; } = Guid.NewGuid();
        public void AddItem(OrderItem item) => _items.Add(item);
        public double SubTotal() => _items.Sum(i => i.TotalPrice);
        public void SetStatus(OrderStatus status) => Status = status;
    }

    public interface IPayment
    {
        void ProcessPayment(double amount);
    }

    public class CreditCardPayment : IPayment
    {
        private readonly string _cardNumber;
        public CreditCardPayment(string cardNumber) => _cardNumber = cardNumber;
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing credit card payment {_cardNumber} for {amount:C}");
        }
    }

    public class PayPalPayment : IPayment
    {
        private readonly string _account;
        public PayPalPayment(string account) => _account = account;
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing PayPal payment {_account} for {amount:C}");
        }
    }

    public class BankTransferPayment : IPayment
    {
        private readonly string _bankAccount;
        public BankTransferPayment(string bankAccount) => _bankAccount = bankAccount;
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing bank transfer {_bankAccount} for {amount:C}");
        }
    }

    public interface IDelivery
    {
        void DeliverOrder(Order order);
    }

    public class CourierDelivery : IDelivery
    {
        private readonly string _courierService;
        public CourierDelivery(string courierService) => _courierService = courierService;
        public void DeliverOrder(Order order)
        {
            Console.WriteLine($"Order {order.Id} will be delivered by courier {_courierService}");
        }
    }

    public class PostDelivery : IDelivery
    {
        public void DeliverOrder(Order order)
        {
            Console.WriteLine($"Order {order.Id} will be sent via postal service");
        }
    }

    public class PickUpPointDelivery : IDelivery
    {
        private readonly string _pickupPoint;
        public PickUpPointDelivery(string pickupPoint) => _pickupPoint = pickupPoint;
        public void DeliverOrder(Order order)
        {
            Console.WriteLine($"Order {order.Id} is ready for pickup at {_pickupPoint}");
        }
    }

    public interface INotification
    {
        void SendNotification(string message);
    }

    public class NotificationEmail : INotification
    {
        private readonly string _email;
        public NotificationEmail(string email) => _email = email;
        public void SendNotification(string message)
        {
            Console.WriteLine($"Email to {_email}: {message}");
        }
    }

    public class NotificationSms : INotification
    {
        private readonly string _phone;
        public  NotificationSms(string phone) => _phone = phone;
        public void SendNotification(string message)
        {
            Console.WriteLine($"SMS to {_phone}: {message}");
        }
    }

    public interface IDiscountRule
    {
        double Apply(Order order, double currentAmount);
    }

    public class DiscountNoDiscountRule : IDiscountRule
    {
        public double Apply(Order order, double currentAmount) => currentAmount;
    }

    public class DiscountPercentageTotalDiscountRule : IDiscountRule
    {
        private readonly double _threshold;
        private readonly double _percentage;
        public DiscountPercentageTotalDiscountRule(double threshold, double percentage)
        {
            _threshold = threshold;
            _percentage = percentage;
        }
        public double Apply(Order order, double currentAmount)
        {
            if (order.SubTotal() >= _threshold) return currentAmount * (1 - _percentage);
            return currentAmount;
        }
    }

    public class DiscountFixedAmountDiscountRule : IDiscountRule
    {
        private readonly double _minTotal;
        private readonly double _amount;
        public DiscountFixedAmountDiscountRule(double minTotal, double amount)
        {
            _minTotal = minTotal;
            _amount = amount;
        }
        public double Apply(Order order, double currentAmount)
        {
            if (order.SubTotal() >= _minTotal) return Math.Max(0, currentAmount - _amount);
            return currentAmount;
        }
    }

    public class DiscountCalculator
    {
        private readonly IEnumerable<IDiscountRule> _rules;
        public DiscountCalculator(IEnumerable<IDiscountRule> rules) => _rules = rules;
        public double CalculateFinalAmount(Order order)
        {
            double amount = order.SubTotal();
            foreach (var rule in _rules) amount = rule.Apply(order, amount);
            return amount;
        }
    }

    public interface IOrderRepository
    {
        void Save(Order order);
    }

    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _store = new();
        public void Save(Order order)
        {
            _store.Add(order);
            Console.WriteLine($"Order {order.Id} saved. Status: {order.Status}");
        }
    }
    /*
    public class OrderNotifuer
    {
        public OrderNotifuer (IEnumerable<INotification> notifications)
            {
            _notifications = notifications;
            }
        private readonly IEnumerable<INotification> _notifications;
        public void NotifyAll(string message)
        {
            foreach (var n in _notifications) n.SendNotification(message);
        }
    }
    */
    public class OrderService
    {
        private readonly DiscountCalculator _discountCalculator;
        private readonly IOrderRepository _orderRepository;
        private readonly IEnumerable<INotification> _notifications;
        public OrderService(DiscountCalculator discountCalculator, IOrderRepository orderRepository, IEnumerable<INotification> notifications)
        {
            _discountCalculator = discountCalculator;
            _orderRepository = orderRepository;
            _notifications = notifications;
        }
        public void PlaceOrder(Order order)
        {
            double finalAmount = _discountCalculator.CalculateFinalAmount(order);
            order.Payment.ProcessPayment(finalAmount);
            order.SetStatus(OrderStatus.Paid);
            _orderRepository.Save(order);
            NotifyAll($"Order {order.Id} has been paid. Amount: {finalAmount:C}");
            order.Delivery.DeliverOrder(order);
            order.SetStatus(OrderStatus.Shipped);
            _orderRepository.Save(order);
            NotifyAll($"Order {order.Id} has been shipped");
        }
        private void NotifyAll(string message)
        {
            foreach (var n in _notifications) n.SendNotification(message);
        }
    }

    public static class PRACTICE
    {
        public static void Main()
        {
            var order = new Order
            {
                CustomerEmail = "customer@example.com",
                CustomerPhone = "+123456789"
            };
            order.AddItem(new OrderItem("Laptop", 1, 1500));
            order.AddItem(new OrderItem("Mouse", 2, 25));
            order.Payment = new CreditCardPayment("**** **** **** 1234");
            order.Delivery = new CourierDelivery("FackShip");

            var discountRules = new List<IDiscountRule>
            {
                new DiscountPercentageTotalDiscountRule(1000, 0.1),
                new DiscountFixedAmountDiscountRule(500, 20)
            };
            var discountCalculator = new DiscountCalculator(discountRules);

            var notifications = new List<INotification>
            {
                new NotificationEmail(order.CustomerEmail),
                new NotificationSms(order.CustomerPhone)
            };

            var repository = new InMemoryOrderRepository();

            var orderService = new OrderService(discountCalculator, repository, notifications);

            orderService.PlaceOrder(order);
        }
    }
}
