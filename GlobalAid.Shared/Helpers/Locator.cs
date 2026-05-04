using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using GlobalAid.Shared.Interfaces;
using GlobalAid.Shared.ViewModels;

namespace GlobalAid.Shared.Locator
{
    public class Locator
    {
        // El contenedor que llenamos en MauiProgram
        public static IServiceProvider Servidor { get; set; }

        // Propiedad limpia para la navegación
        public static INavigationService NavigationService => Servidor.GetRequiredService<INavigationService>();

        // Acceso rápido al NavViewModel para usarlo en el Menú
        public static NavViewModel Nav => GetViewModel<NavViewModel>();

        #region Contenedor de ViewModels (Estilo MySonda)
        private static Dictionary<Type, object> servicecontainer = new Dictionary<Type, object>();

        public static T GetViewModel<T>() where T : new()
        {
            if (!servicecontainer.ContainsKey(typeof(T)))
            {
                servicecontainer.Add(typeof(T), new T());
            }
            return (T)servicecontainer[typeof(T)];
        }
        #endregion
    }
}