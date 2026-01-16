//2222222222222222222222222222222222222222


//using System;

//namespace Module6Inheritance
//{


//    class Device
//    {
//        protected string name;
//        protected string description;

//        public Device(string name, string description)
//        {
//            this.name = name;
//            this.description = description;
//        }

//        public virtual void Sound()
//        {
//            Console.WriteLine("Device makes a sound.");
//        }

//        public void Show()
//        {
//            Console.WriteLine($"Device name: {name}");
//        }

//        public void Desc()
//        {
//            Console.WriteLine($"Description: {description}");
//        }
//    }



//    class Kettle : Device
//    {
//        public Kettle(string description)
//            : base("Kettle", description)
//        {
//        }

//        public override void Sound()
//        {
//            Console.WriteLine("Kettle sound: Whistle");
//        }
//    }


//    class Microwave : Device
//    {
//        public Microwave(string description)
//            : base("Microwave", description)
//        {
//        }

//        public override void Sound()
//        {
//            Console.WriteLine("Microwave sound: Beep-beep");
//        }
//    }



//    class Car : Device
//    {
//        public Car(string description)
//            : base("Car", description)
//        {
//        }

//        public override void Sound()
//        {
//            Console.WriteLine("Car sound: Vroom vroom");
//        }
//    }



//    class Steamboat : Device
//    {
//        public Steamboat(string description)
//            : base("Steamboat", description)
//        {
//        }

//        public override void Sound()
//        {
//            Console.WriteLine("Steamboat sound: Tuuuu");
//        }
//    }



//    class Program
//    {
//        static void Main()
//        {
//            Device[] devices =
//            {
//                new Kettle("Electric kettle for boiling water"),
//                new Microwave("Kitchen appliance for heating food"),
//                new Car("Passenger vehicle with internal combustion engine"),
//                new Steamboat("Water transport powered by steam engine")
//            };

//            foreach (Device device in devices)
//            {
//                device.Show();
//                device.Desc();
//                device.Sound();
//                Console.WriteLine();
//            }
//        }
//    }
//}
