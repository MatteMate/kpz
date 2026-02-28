namespace Lab4.Mediator
{
    // Mediator interface
    public interface ICommandCentre
    {
        void RegisterRunway(Runway runway);
        void RegisterAircraft(Aircraft aircraft);
        bool RequestLanding(Aircraft aircraft);
        void RequestTakeOff(Aircraft aircraft);
    }

    // Concrete Mediator
    public class CommandCentre : ICommandCentre
    {
        private readonly List<Runway> _runways = new();
        private readonly List<Aircraft> _aircrafts = new();

        public void RegisterRunway(Runway runway)
        {
            _runways.Add(runway);
            runway.SetMediator(this);
        }

        public void RegisterAircraft(Aircraft aircraft)
        {
            _aircrafts.Add(aircraft);
            aircraft.SetMediator(this);
        }

        public bool RequestLanding(Aircraft aircraft)
        {
            Console.WriteLine($"[CommandCentre] Aircraft {aircraft.Name} requests landing.");
            Console.WriteLine("[CommandCentre] Checking available runways...");

            foreach (var runway in _runways)
            {
                if (!runway.IsBusy)
                {
                    Console.WriteLine($"[CommandCentre] Runway {runway.Id} is free. Approving landing.");
                    runway.SetBusy(true);
                    aircraft.CurrentRunwayId = runway.Id;
                    runway.HighlightRed();
                    Console.WriteLine($"[CommandCentre] Aircraft {aircraft.Name} has landed on Runway {runway.Id}.");
                    return true;
                }
            }

            Console.WriteLine("[CommandCentre] No available runways. Landing denied.");
            return false;
        }

        public void RequestTakeOff(Aircraft aircraft)
        {
            Console.WriteLine($"[CommandCentre] Aircraft {aircraft.Name} requests take-off.");

            if (aircraft.CurrentRunwayId == null)
            {
                Console.WriteLine("[CommandCentre] Aircraft is not on any runway.");
                return;
            }

            var runway = _runways.FirstOrDefault(r => r.Id == aircraft.CurrentRunwayId);
            if (runway != null)
            {
                runway.SetBusy(false);
                runway.HighlightGreen();
                aircraft.CurrentRunwayId = null;
                Console.WriteLine($"[CommandCentre] Aircraft {aircraft.Name} has taken off from Runway {runway.Id}.");
            }
        }
    }

    // Colleague: Aircraft (no longer knows about Runway directly)
    public class Aircraft
    {
        public string Name { get; }
        private ICommandCentre? _mediator;
        public Guid? CurrentRunwayId { get; set; }

        public Aircraft(string name)
        {
            Name = name;
        }

        public void SetMediator(ICommandCentre mediator)
        {
            _mediator = mediator;
        }

        public void Land()
        {
            Console.WriteLine($"\nAircraft {Name} is requesting to land...");
            _mediator?.RequestLanding(this);
        }

        public void TakeOff()
        {
            Console.WriteLine($"\nAircraft {Name} is requesting to take off...");
            _mediator?.RequestTakeOff(this);
        }
    }

    // Colleague: Runway (no longer knows about Aircraft directly)
    public class Runway
    {
        public Guid Id { get; } = Guid.NewGuid();
        public bool IsBusy { get; private set; }
        private ICommandCentre? _mediator;

        public void SetMediator(ICommandCentre mediator)
        {
            _mediator = mediator;
        }

        public void SetBusy(bool busy)
        {
            IsBusy = busy;
        }

        public void HighlightRed()
        {
            Console.WriteLine($"[Runway {Id}] Status: BUSY (red)");
        }

        public void HighlightGreen()
        {
            Console.WriteLine($"[Runway {Id}] Status: FREE (green)");
        }
    }
}
