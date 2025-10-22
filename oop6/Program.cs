namespace oop6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            Point3D P = new Point3D(10, 10, 10);
            Console.WriteLine(P.ToString());

            Point3D P1 = ReadPoint("P1");
            Point3D P2 = ReadPoint("P2");

            Console.WriteLine($"\nP1: {P1}");
            Console.WriteLine($"P2: {P2}");
            Console.WriteLine(P1 == P2 ? "P1 == P2" : "P1 != P2");

            Point3D[] points = new Point3D[]
            {
new Point3D(5, 3, 1),
new Point3D(2, 8, 4),
new Point3D(5, 1, 2),
new Point3D(1, 4, 3)
            };

            Console.WriteLine("\nBefore Sorting:");
            foreach (var pt in points)
                Console.WriteLine(pt);

            Array.Sort(points);

            Console.WriteLine("\nAfter Sorting by X then Y:");
            foreach (var pt in points)
                Console.WriteLine(pt);

            Point3D cloned = (Point3D)P1.Clone();
            Console.WriteLine($"\nCloned Point of P1: {cloned}");
        }

        static Point3D ReadPoint(string pointName)
        {
            int x = ReadInt($"Enter {pointName} X: ");
            int y = ReadInt($"Enter {pointName} Y: ");
            int z = ReadInt($"Enter {pointName} Z: ");
            return new Point3D(x, y, z);
        }

        static int ReadInt(string message)
        {
            int result;
            bool valid;
            do
            {
                Console.WriteLine(message);
                string input = Console.ReadLine();
                valid = int.TryParse(input, out result);
                if (!valid)
                    Console.WriteLine("Please enter a valid integer.");
            } while (!valid);
            return result;
            #endregion


            #region 2
            Console.Write("Enter number 1: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter number 2: ");
            double num2 = Convert.ToDouble(Console.ReadLine());


            Console.WriteLine("Add: " + Maths.Add(num1, num2));
            Console.WriteLine("Subtract: " + Maths.Subtract(num1, num2));
            Console.WriteLine("Multiply: " + Maths.Multiply(num1, num2));
            Console.WriteLine("Divide: " + Maths.Divide(num1, num2));
            Console.ReadLine();
            #endregion

            #region 3
            Console.Write("Enter user type (regular, premium, guest): ");
            string userType = Console.ReadLine().ToLower();

            Console.Write("Enter user name: ");
            string userName = Console.ReadLine();

            User user;

            switch (userType)
            {
                case "regular":
                    user = new RegularUser(userName);
                    break;
                case "premium":
                    user = new PremiumUser(userName);
                    break;
                case "guest":
                    user = new GuestUser(userName);
                    break;
                default:
                    Console.WriteLine("Invalid user type.");
                    return; // فقط إذا كانت Main void هذا صحيح
            }

            Console.Write("Enter product price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Enter product quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            Discount discount = user.GetDiscount();

            decimal discountAmount = 0;

            if (discount != null)
            {
                discountAmount = discount.CalculateDiscount(price, quantity);
            }

            decimal totalPrice = price * quantity;
            decimal finalPrice = totalPrice - discountAmount;

            Console.WriteLine($"Original Total: ${totalPrice}");
            Console.WriteLine($"Discount Amount: ${discountAmount}");
            Console.WriteLine($"Final Price After Discount: ${finalPrice}");

            Console.ReadLine();
        #endregion

    }
    }
            
    }

    

