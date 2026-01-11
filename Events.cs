namespace Tankard
{
    public static class Events
    {
        // General Events

        public static event EventHandler BeforeGameBooted;
        public static void InvokeBeforeGameBooted()
        {
            BeforeGameBooted?.Invoke(null, EventArgs.Empty);
        }

        public static event EventHandler AfterGameBooted;
        public static void InvokeAfterGameBooted()
        {
            AfterGameBooted?.Invoke(null, EventArgs.Empty);
        }
    }
}