using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
    }

    public class Order
    {
        private List<Product> products;
        private IDiscount _discount;
        public Order(IDiscount discount)
        {
            products = new List<Product>();
            _discount = discount;
        }
        //методы для добавления товаров в заказ
        public void AddProduct(Product product)
        {
            products.Add(product);
        }
        public double GetTotalPrice() {
            return _discount.CalculateOrder(this);
        }
    }

    public interface IDiscount
    {
        //расчета общей стоимости заказа с учетом скидок
        double CalculateOrder(Order order);
    }
    public class PartnerDiscount : IDiscount
    {
        public double CalculateOrder(Order order)
        {
            return 0;
        }
    }
    public class UserDiscount : IDiscount
    {
        public double CalculateOrder(Order order)
        {
            return 1;
        }
    }

}
