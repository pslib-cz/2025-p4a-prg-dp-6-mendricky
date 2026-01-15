using System;

namespace ServerConfiguration
{
    public class ServerConfig
    {
        public string Address { get; }
        public int Port { get; }
        public bool UseEncryption { get; }
        public int MaxConnections { get; }
        public int Timeout { get; }
        public bool EnableLogging { get; }

        internal ServerConfig(
            string address,
            int port,
            bool useEncryption,
            int maxConnections,
            int timeout,
            bool enableLogging)
        {
            Address = address;
            Port = port;
            UseEncryption = useEncryption;
            MaxConnections = maxConnections;
            Timeout = timeout;
            EnableLogging = enableLogging;
        }


        public static IAddressStep Create() => new ServerConfigBuilder();

        public override string ToString()
        {
            return $"ServerConfig [Address={Address}, Port={Port}, Encryption={UseEncryption}, Connections={MaxConnections}, Timeout={Timeout}s, Logging={EnableLogging}]";
        }
    }


    public interface IAddressStep
    {
        IPortStep AtAddress(string address);
    }

    public interface IPortStep
    {
        IOptionalSteps OnPort(int port);
    }

    public interface IOptionalSteps
    {
        IOptionalSteps WithEncryption();
        IOptionalSteps WithMaxConnections(int maxConnections);
        IOptionalSteps WithTimeout(int seconds);
        IOptionalSteps WithLogging();
        ServerConfig Build();
    }


    internal class ServerConfigBuilder : IAddressStep, IPortStep, IOptionalSteps
    {
        private string _address = null!;
        private int _port;
        private bool _useEncryption = false;
        private int _maxConnections = 100;
        private int _timeout = 30;
        private bool _enableLogging = false;

        public IPortStep AtAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Address cannot be empty.");
            _address = address;
            return this;
        }

        public IOptionalSteps OnPort(int port)
        {
            if (port < 1 || port > 65535)
                throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");
            _port = port;
            return this;
        }

        public IOptionalSteps WithEncryption()
        {
            _useEncryption = true;
            return this;
        }

        public IOptionalSteps WithMaxConnections(int maxConnections)
        {
            if (maxConnections <= 0)
                throw new ArgumentException("Max connections must be greater than 0.");
            _maxConnections = maxConnections;
            return this;
        }

        public IOptionalSteps WithTimeout(int seconds)
        {
            if (seconds < 0)
                throw new ArgumentException("Timeout cannot be negative.");
            _timeout = seconds;
            return this;
        }

        public IOptionalSteps WithLogging()
        {
            _enableLogging = true;
            return this;
        }

        public ServerConfig Build()
        {
            return new ServerConfig(_address, _port, _useEncryption, _maxConnections, _timeout, _enableLogging);
        }
    }
}
