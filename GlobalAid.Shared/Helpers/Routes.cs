namespace GlobalAid.Shared.Helpers
{
    public class Routes
    {
        public static string ObtenerRuta(PagesKeys page)
        {
            return page switch
            {
                PagesKeys.Login => "/",
                PagesKeys.RegistroUsuarios => "/Registro",
                PagesKeys.ListaDesastres => "/ListaDesastres",
                PagesKeys.Home => "/Home",
                PagesKeys.Configuracion=> "/Configuracion",
                PagesKeys.Victimas => "/Victimas",
                PagesKeys.Sincronizacion => "/Sincronizacion",
                _ => "/"
            };
        }
    }
}