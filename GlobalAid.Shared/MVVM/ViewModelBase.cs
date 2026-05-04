using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace GlobalAid.Shared.MVVM
{
    public class ViewModelBase : ObservableObject
    {
        #region Propiedades de Estado (Carga y Errores)
        private bool procesando;
        /// <summary>
        /// Indica si la pantalla está realizando una operación (ej. Sincronizando)
        /// </summary>
        public bool Procesando { get => procesando; set => Set(ref procesando, value); }

        private string mensajeProcesando = string.Empty;
        public string MensajeProcesando { get => mensajeProcesando; set => Set(ref mensajeProcesando, value); }

        private bool existeError;
        public bool ExisteError { get => existeError; set => Set(ref existeError, value); }

        private string mensajeError = string.Empty;
        public string MensajeError { get => mensajeError; set => Set(ref mensajeError, value); }
        #endregion

        #region Información de Sesión (GlobalAid Context)
        private string usuarioLogueado = "Invitado";
        public string UsuarioLogueado { get => usuarioLogueado; set => Set(ref usuarioLogueado, value); }

        private Guid idUsuarioLogueado;
        public Guid IdUsuarioLogueado { get => idUsuarioLogueado; set => Set(ref idUsuarioLogueado, value); }
        #endregion

        #region Constructor
        public ViewModelBase()
        {
            // Aquí inicializamos estados por defecto
            this.Procesando = false;
            this.ExisteError = false;
        }
        #endregion

        #region Métodos Globales
        /// <summary>
        /// Limpia los mensajes de error y estado
        /// </summary>
        public void LimpiarEstado()
        {
            this.Procesando = false;
            this.ExisteError = false;
            this.MensajeError = string.Empty;
            this.MensajeProcesando = string.Empty;
        }
        #endregion
    }
}