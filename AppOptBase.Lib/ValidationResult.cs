namespace AppOptBase.Lib
{
    public class ValidationResult
    {
        private readonly List<string> _errors = new();

        public IReadOnlyList<string> Errors => _errors.AsReadOnly();

        public bool IsValid => _errors.Count == 0;

        public void AddError(string message)
        {
            _errors.Add(message);
        }

        public string Summary => string.Join(Environment.NewLine, _errors);
    }
}
