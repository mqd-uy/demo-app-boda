namespace AppBoda.Web.Models
{
    public class AppState
    {
        public State Estado { get; set; }

        public AppState() {
            Estado = State.Previa;
        }
    }

    public enum State
    {
        Previa,
        Normal,
        Suspendida,
        Cancelada
    }
}
