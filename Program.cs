using LINQ.Exercise2;

namespace LINQ;

class Program
{
    static void Main(string[] args)
    {
        var customers = new List<Customer>()
        {
            new Customer { Id = 1, Name = "Alice" },
            new Customer { Id = 2, Name = "Bob" },
            new Customer { Id = 3, Name = "Charlie" },
            new Customer { Id = 4, Name = "David" },
            new Customer { Id = 5, Name = "John" },
        };
        
        var orders = new List<Order>()
        {
            new Order { Id = 1, CustomerId = 1, OrderDate = new DateTime(2026,1, 10), TotalAmount = 250, IsCompleted = true },
            new Order { Id = 2, CustomerId = 2, OrderDate = new DateTime(2025, 2, 15), TotalAmount = 150, IsCompleted = false },
            new Order { Id = 3, CustomerId = 1, OrderDate = new DateTime(2026, 3, 5), TotalAmount = 300, IsCompleted = true },
            new Order { Id = 4, CustomerId = 3, OrderDate = new DateTime(2025, 4, 25), TotalAmount = 450, IsCompleted = true },
            new Order { Id = 5, CustomerId = 4, OrderDate = new DateTime(2025, 5, 30), TotalAmount = 200, IsCompleted = false },
            new Order { Id = 6, CustomerId = 5, OrderDate = new DateTime(2025, 5, 5), TotalAmount = 500, IsCompleted = false },
            new Order { Id = 6, CustomerId = 5, OrderDate = new DateTime(2025, 7, 5), TotalAmount = 500, IsCompleted = true },
        };
        
        //Total amount of money spent by each customer 
        var totalspentByCustomer = from order in orders 
                                   where order.IsCompleted == true
                                   group order by order.CustomerId into customerOrders
                                   join customer in customers on customerOrders.Key equals customer.Id
                                   select new 
                                   {
                                       CustomerName = customer.Name,
                                       TotalSpent = customerOrders.Sum(o => o.TotalAmount)
                                   };
        foreach (var item in totalspentByCustomer)
        {
            Console.WriteLine($"Customer: {item.CustomerName}, Total Spent: {item.TotalSpent}");
        }
        
        //Average order price for completed orders
        var averageOrderprice = from order in orders     
                                where order.IsCompleted == true
                                group order by order.CustomerId into customerOrders    
                                join customer in customers on customerOrders.Key equals customer.Id
                                select new 
                                {
                                    CustomerName = customer.Name,
                                    AveragePrice = customerOrders.Average(o => o.TotalAmount)
                                };
        foreach (var item in averageOrderprice)
        {
            Console.WriteLine($"Customer: {item.CustomerName}, Average Order Price: {item.AveragePrice}");
        }
        
        //Last order date for each customer 
        var lastOrderDare = from order in orders
                                where order.IsCompleted == true 
                                group order by order.CustomerId into customerOrders
                                join customer in customers on customerOrders.Key equals customer.Id
                                select new
                                {
                                    CustomerName= customer.Name,
                                    LastOrderDate = customerOrders.Max(o => o.OrderDate)
                                };
        foreach (var item in lastOrderDare)
        {
            Console.WriteLine($"Customer name: {item.CustomerName}, Last Order Date: {DateOnly.FromDateTime(item.LastOrderDate)}");
        }
        
        //Check the status of customers
        var statuscheck = from order in orders
                        where order.IsCompleted == true
                        group order by order.CustomerId into customerOrders
                        join customer in customers on customerOrders.Key equals customer.Id
                        select new
                        {
                            CustomerName = customer.Name,
                            FirstOrderDate = customerOrders.Min(o => o.OrderDate),                            
                            LastOrderDate = customerOrders.Max(o => o.OrderDate)
                        };
        foreach (var item in statuscheck)
        {
            Console.Write($"{item.CustomerName}: ");
     
                if (DateTime.Now - item.FirstOrderDate <= TimeSpan.FromDays(30)) 
                {
                    Console.WriteLine("Status-> New Customer");
                }
                else if(DateTime.Now - item.LastOrderDate <= TimeSpan.FromDays(90))
                {
                    Console.WriteLine("Status-> Active Customer");
                }
                else
                {
                    Console.WriteLine("Status-> Inactive Customer");
                };
        }
        
        //check the best month for sales
        var bestMonth = from order in orders
                            where order.IsCompleted == true
                            group order by order.CustomerId into customerOrders
                            select new
                            {
                                CustomerName = customerOrders.Key,
                                BestMonth = 
                                    (from order in customerOrders
                                     group order by order.OrderDate.Month into monthGroup
                                     select new
                                     {
                                         OrderMonth = monthGroup.Key,
                                         TotalSales = monthGroup.Sum(o => o.TotalAmount)
                                     })
                                    .OrderByDescending(m => m.TotalSales).First()
                            };
        foreach (var item in bestMonth)
        {
            Console.WriteLine($"Customer ID: {item.CustomerName}, Best Month: {item.BestMonth.OrderMonth}, Total Sales: {item.BestMonth.TotalSales}");
        }
        
        
        /*============================================================================================================*/
        
       
        var departments = new Department[]
        {
            new Department { Id = 1, Name = "Engineering" },
            new Department { Id = 2, Name = "Finance" },
            new Department { Id = 3, Name = "HR" },
        };

        var employees = new Employee[]
        {
            new Employee { Id = 1, Name = "John", DepartmentId = 1, Salary = 10000, IsActive = true },
            new Employee { Id = 2, Name = "Alice", DepartmentId = 1, Salary = 9000, IsActive = true },

            new Employee { Id = 3, Name = "Jane", DepartmentId = 2, Salary = 5000, IsActive = false },
            new Employee { Id = 4, Name = "Frank", DepartmentId = 2, Salary = 6000, IsActive = true },

            new Employee { Id = 5, Name = "Bob", DepartmentId = 3, Salary = 8000, IsActive = true },
            new Employee { Id = 6, Name = "Diana", DepartmentId = 3, Salary = 8500, IsActive = true },
        };

        var projects = new Project[]
        {
            new Project { Id = 1, Name = "MyBank" },
            new Project { Id = 2, Name = "Internet Tools" },
            new Project { Id = 3, Name = "HR Management" },
            new Project { Id = 4, Name = "Payroll System" },
        };

        var employeeProjects = new EmployeeProject[]
        {
            new EmployeeProject { EmployeeId = 1, ProjectId = 1 },
            new EmployeeProject { EmployeeId = 1, ProjectId = 2 },
            new EmployeeProject { EmployeeId = 2, ProjectId = 3 },
            new EmployeeProject { EmployeeId = 3, ProjectId = 4 },
            new EmployeeProject { EmployeeId = 3, ProjectId = 3 },
            new EmployeeProject { EmployeeId = 4, ProjectId = 2 },
            new EmployeeProject { EmployeeId = 5, ProjectId = 3 },
            new EmployeeProject { EmployeeId = 5, ProjectId = 1 },
        };
        
        //find active employees in each department which work at least in one project
        var asctiveEmployeesInProjects = from emp in employees
                                     where emp.IsActive == true
                                     join empProj in employeeProjects on emp.Id equals empProj.EmployeeId
                                     join dept in departments on emp.DepartmentId equals dept.Id
                                     select new
                                     {
                                         EmployeeName = emp.Name,
                                         DepartmentName = dept.Name
                                     };
        foreach (var item in asctiveEmployeesInProjects)
        {
            Console.WriteLine($"Employee: {item.EmployeeName}, Department: {item.DepartmentName}");
        }
        
        //find the average salary of employees in each department
        var averageSalaryByDepartment = from emp in employees
            group emp by emp.DepartmentId
            into deptGroup
            join dep in departments on deptGroup.Key equals dep.Id
            orderby deptGroup.Average(e => e.Salary) descending
            select new
            {
                DepartmentName = dep.Name,
                averageSalary = deptGroup.Average(e => e.Salary)
            };
        foreach (var item in averageSalaryByDepartment)
        {
            Console.WriteLine($"Department: {item.DepartmentName}, Average Salary: {item.averageSalary}");
        }
        
        //top 3 highest paid employees across the company
        var top3HighestPaidEmployees = (from emp in employees
                                        orderby emp.Salary descending
                                        select emp).Take(3);
        foreach (var item in top3HighestPaidEmployees)
        {
            Console.WriteLine($"Employee: {item.Name}, Salary: {item.Salary}");
        }
    }
}