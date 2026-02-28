namespace Lab2.AbstractFactory
{
    // Abstract products
    public interface ILaptop
    {
        string Brand { get; }
        void ShowSpecs();
    }

    public interface INetbook
    {
        string Brand { get; }
        void ShowSpecs();
    }

    public interface IEBook
    {
        string Brand { get; }
        void ShowSpecs();
    }

    public interface ISmartphone
    {
        string Brand { get; }
        void ShowSpecs();
    }

    // Abstract factory
    public interface IDeviceFactory
    {
        ILaptop CreateLaptop();
        INetbook CreateNetbook();
        IEBook CreateEBook();
        ISmartphone CreateSmartphone();
    }

    // IProne products
    public class IProneLaptop : ILaptop
    {
        public string Brand => "IProne";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} Laptop] 16\" Retina, M3 Pro, 32GB RAM");
    }

    public class IProneNetbook : INetbook
    {
        public string Brand => "IProne";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} Netbook] 13\" Air, M2, 16GB RAM");
    }

    public class IProneEBook : IEBook
    {
        public string Brand => "IProne";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} EBook] 10\" iPad Reader, 128GB");
    }

    public class IProneSmartphone : ISmartphone
    {
        public string Brand => "IProne";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} Smartphone] 6.7\" OLED, A18 chip, 256GB");
    }

    // Kiaomi products
    public class KiaomiLaptop : ILaptop
    {
        public string Brand => "Kiaomi";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} Laptop] 15\" IPS, Snapdragon X, 16GB RAM");
    }

    public class KiaomiNetbook : INetbook
    {
        public string Brand => "Kiaomi";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} Netbook] 12\" IPS, Intel N100, 8GB RAM");
    }

    public class KiaomiEBook : IEBook
    {
        public string Brand => "Kiaomi";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} EBook] 7\" E-Ink, 64GB, Wi-Fi");
    }

    public class KiaomiSmartphone : ISmartphone
    {
        public string Brand => "Kiaomi";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} Smartphone] 6.5\" AMOLED, Dimensity 9200, 128GB");
    }

    // Balaxy products  
    public class BalaxyLaptop : ILaptop
    {
        public string Brand => "Balaxy";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} Laptop] 15.6\" AMOLED, Intel i7, 32GB RAM");
    }

    public class BalaxyNetbook : INetbook
    {
        public string Brand => "Balaxy";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} Netbook] 12\" OLED, Intel i5, 8GB RAM");
    }

    public class BalaxyEBook : IEBook
    {
        public string Brand => "Balaxy";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} EBook] 8\" E-Ink, 128GB, Stylus");
    }

    public class BalaxySmartphone : ISmartphone
    {
        public string Brand => "Balaxy";
        public void ShowSpecs() => Console.WriteLine($"[{Brand} Smartphone] 6.8\" Dynamic AMOLED, Exynos 2400, 256GB");
    }

    // Concrete factories
    public class IProneFactory : IDeviceFactory
    {
        public ILaptop CreateLaptop() => new IProneLaptop();
        public INetbook CreateNetbook() => new IProneNetbook();
        public IEBook CreateEBook() => new IProneEBook();
        public ISmartphone CreateSmartphone() => new IProneSmartphone();
    }

    public class KiaomiFactory : IDeviceFactory
    {
        public ILaptop CreateLaptop() => new KiaomiLaptop();
        public INetbook CreateNetbook() => new KiaomiNetbook();
        public IEBook CreateEBook() => new KiaomiEBook();
        public ISmartphone CreateSmartphone() => new KiaomiSmartphone();
    }

    public class BalaxyFactory : IDeviceFactory
    {
        public ILaptop CreateLaptop() => new BalaxyLaptop();
        public INetbook CreateNetbook() => new BalaxyNetbook();
        public IEBook CreateEBook() => new BalaxyEBook();
        public ISmartphone CreateSmartphone() => new BalaxySmartphone();
    }
}
