namespace ForMidtermsExamination.Entities
{
    //For Transient
    public class TransientService
    {
        private readonly Guid _id;
        public TransientService()
        {
            _id = Guid.NewGuid();
        }

        public Guid GetId() => _id;
    }

    //For Scoped
    public class ScopedService
    {
        private readonly Guid _id;
        public ScopedService()
        {
            _id = Guid.NewGuid();
        }
        public Guid GetId() => _id;
    }

    //For Singleton
    public class SingletonService
    {
        private readonly Guid _id;
        public SingletonService()
        {
            _id = Guid.NewGuid();
        }
        public Guid GetId() => _id;
    }
}
