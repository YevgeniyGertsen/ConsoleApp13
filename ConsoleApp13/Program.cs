using ConsoleApp13.Creator;
using ConsoleApp13.Documents;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ConsoleApp13
{
    public interface IDatabaseConnection
    {
        void Connect();
        void Disconnect();
        DataTable ExecuteQuery(string query);
    }

    public class MySqlConnection : IDatabaseConnection
    {
        public void Connect()
        {
            throw new NotImplementedException();
        }

        public void Disconnect()
        {
            throw new NotImplementedException();
        }

        public DataTable ExecuteQuery(string query)
        {
            throw new NotImplementedException();
        }
    }

    public class SqlServerConnection : IDatabaseConnection
    {
        public void Connect()
        {
            throw new NotImplementedException();
        }

        public void Disconnect()
        {
            throw new NotImplementedException();
        }

        public DataTable ExecuteQuery(string query)
        {
            throw new NotImplementedException();
        }
    }

    public class OracleConnection : IDatabaseConnection
    {
        public void Connect()
        {
            throw new NotImplementedException();
        }

        public void Disconnect()
        {
            throw new NotImplementedException();
        }

        public DataTable ExecuteQuery(string query)
        {
            throw new NotImplementedException();
        }
    }

    //factoryMethod
    public class DatabaseConnectionFactory
    {
        public IDatabaseConnection CreateConnection(string connType)
        {
            if (connType == "mysql")
            {
                return new MySqlConnection();
            }
            else if (connType == "sqlServer")
            {
                return new SqlServerConnection();
            }
            else
            {
                return new OracleConnection();
            }
        }
    }



    public interface ITodItem
    {
        void Print();
    }

    //Concreate Product
    public class WorkToDoItem : ITodItem
    {
        private string _description;
        private DateTime _dueDate;
        public WorkToDoItem(string _description, DateTime _dueDate)
        {
            this._description = _description;
            this._dueDate = _dueDate;
        }
        public void Print()
        {
            Console.WriteLine("Work ToDo Item:");
            Console.WriteLine("Description: "+ _description);
            Console.WriteLine("Due Date: "+ _dueDate.ToShortDateString());
        }
    }

    public class PersonalToDoItem : ITodItem
    {
        private string _description;
        private DateTime _dueDate;
        public PersonalToDoItem(string _description, DateTime _dueDate)
        {
            this._description = _description;
            this._dueDate = _dueDate;
        }
        public void Print()
        {
            Console.WriteLine("Personal ToDo Item:");
            Console.WriteLine("Description: " + _description);
            Console.WriteLine("Due Date: " + _dueDate.ToShortDateString());
        }
    }




    //Creator
    public abstract class TotoCreator
    {
        public abstract ITodItem CreateToDoItem(string description, DateTime dueDate);
    }

    public class WorkTodoCreator : TotoCreator
    {
        public override ITodItem CreateToDoItem(string description, DateTime dueDate)
        {
            return new WorkToDoItem(description, dueDate);
        }
    }

    public class PersonTodoCreator : TotoCreator
    {
        public override ITodItem CreateToDoItem(string description, DateTime dueDate)
        {
            return new PersonalToDoItem(description, dueDate);
        }
    }



    public interface ITransport
    {
        void Move();
        void FuelUp();

    }

    public class Car : ITransport  
    {
        public void FuelUp()
        {
            throw new NotImplementedException();
        }

        public void Move()
        {
            throw new NotImplementedException();
        }
    }

    public class Motorcycle : ITransport
    {
        public void FuelUp()
        {
            throw new NotImplementedException();
        }

        public void Move()
        {
            throw new NotImplementedException();
        }
    }

    public class Plane : ITransport
    {
        public void FuelUp()
        {
            throw new NotImplementedException();
        }

        public void Move()
        {
            throw new NotImplementedException();
        }
    }
    


    public abstract class TransportFactory
    {
        public abstract ITransport CreateTransport();
    }
    public class CarFactory : TransportFactory
    {
        public override ITransport CreateTransport()
        {
            return new Car();
        }
    }

    public class MotorcycleFactory : TransportFactory
    {
        public override ITransport CreateTransport()
        {
            return new Motorcycle();
        }
    }

    public class PlaneFactory : TransportFactory
    {
        public override ITransport CreateTransport()
        {
            return new Plane();
        }
    }

    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.Write("Transport type:");
            int Line = Convert.ToInt32(Console.ReadLine());
            TransportFactory factory = null;
            ITransport transport = null;
            if (Line == 1) 
            {
                factory = new CarFactory ();
            }
            else if (Line == 2)
            {
                factory = new MotorcycleFactory ();
            }
            else if (Line == 3)
            {
                factory = new PlaneFactory ();
            }
            transport = factory.CreateTransport();
        }
    }
}