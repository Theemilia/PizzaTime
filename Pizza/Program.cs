using Pizza;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Text;
using System.Threading.Tasks;

namespace Pizza
{
    // клиент
    class User
    {
        public string Name;
    }

    // пицца
    class Pizza
    {
        public string Name = "";
    }

    // заказ: кто и что заказал
    class Order
    {
        public User Client;
        public Pizza Food;
    }

    // пиццерия
    class Pizzeria
    {
        // готовим и выводим имя на табло
        public void Cook(Order order)
        {
            Console.Write("Ваш заказ готовится");

            // загрузка: 5 точек, по одной в секунду
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(1000); // пауза 1 секунда
                Console.Write(".");
            }

            Console.WriteLine();
            Console.WriteLine("ТАБЛО: " + order.Client.Name + ", ваш заказ готов!");
        }

        // отдаем пиццу
        public void GiveOrder(Order order)
        {
            Console.WriteLine(order.Client.Name + " забрал(а) пиццу " + order.Food.Name);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            User user = new User();
            Pizza pizza = new Pizza();
            Pizzeria pizzeria = new Pizzeria();

            Console.WriteLine("Добро пожаловать в Пицца Итальяно!");
            Console.Write("Введите ваше имя: ");
            user.Name = Console.ReadLine();

            Console.WriteLine("1 - Маргарита");
            Console.WriteLine("2 - Пепперони");
            Console.WriteLine("3 - Четыре сыра");
            Console.WriteLine("4 - Гавайская");

            // спрашиваем, пока пицца не выбрана
            while (pizza.Name == "")
            {
                Console.Write("Введите номер пиццы: ");
                string number = Console.ReadLine();

                if (number == "1") pizza.Name = "Маргарита";
                else if (number == "2") pizza.Name = "Пепперони";
                else if (number == "3") pizza.Name = "Четыре сыра";
                else if (number == "4") pizza.Name = "Гавайская";
                else Console.WriteLine("Некорректный номер");
            }

            // оформляем заказ
            Order order = new Order();
            order.Client = user;
            order.Food = pizza;

            pizzeria.Cook(order);

            Console.WriteLine("Нажмите Enter, чтобы забрать пиццу");
            Console.ReadLine();
            pizzeria.GiveOrder(order);
            Console.ReadLine(); // чтобы окно не закрылось сразу
        }
    }
}