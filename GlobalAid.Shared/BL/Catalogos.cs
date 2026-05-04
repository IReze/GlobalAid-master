using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Data;
using GlobalAid.Shared.Helpers;
using System;
using System.Threading.Tasks;
using BCrypt.Net;

namespace GlobalAid.Shared.BL
{
    public class CatalogosBL
    {
        CatalogosService CtgDAL = new CatalogosService();

        //alta usuario bl

        //listado usuarios
        public async Task<Apiresponse<List<CtgRoles>>> CtgRoles()
        {
            try
            {
                var response = await CtgDAL.CtgRoles();
                if (response.Exito)
                {
                    Console.WriteLine("Listado de usuarios obtenido exitosamente.");
                }
                else
                {
                    Console.WriteLine($"Error operacional: {response.Mensaje}");
                }
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción en BL: {ex.Message}");
                return new Apiresponse<List<CtgRoles>>
                {
                    Exito = false,
                    Mensaje = "Error crítico en la capa de negocio.",
                    data = new List<CtgRoles>()
                };
            }

        }

        //NUEVOS CTGS


        public async Task<Apiresponse<List<CtgGravedad>>> CtgGravedades()
        {
            try
            {
                var response = await CtgDAL.CtgGravedades();
                if (response.Exito)
                {
                    Console.WriteLine("Listado de usuarios obtenido exitosamente.");
                }
                else
                {
                    Console.WriteLine($"Error operacional: {response.Mensaje}");
                }
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción en BL: {ex.Message}");
                return new Apiresponse<List<CtgGravedad>>
                {
                    Exito = false,
                    Mensaje = "Error crítico en la capa de negocio.",
                    data = new List<CtgGravedad>()
                };
            }

        }

        public async Task<Apiresponse<List<CtgTiposDesastres>>> CtgTiposDesastres()
        {
            try
            {
                var response = await CtgDAL.CtgTiposDesastres();
                if (response.Exito)
                {
                    Console.WriteLine("Listado de usuarios obtenido exitosamente.");
                }
                else
                {
                    Console.WriteLine($"Error operacional: {response.Mensaje}");
                }
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción en BL: {ex.Message}");
                return new Apiresponse<List<CtgTiposDesastres>>
                {
                    Exito = false,
                    Mensaje = "Error crítico en la capa de negocio.",
                    data = new List<CtgTiposDesastres>()
                };
            }


        }

        public async Task<Apiresponse<List<CtgPais>>> CtgPais()
        {
            try
            {
                var response = await CtgDAL.CtgPais();
                if (response.Exito)
                {
                    Console.WriteLine("Listado de usuarios obtenido exitosamente.");
                }
                else
                {
                    Console.WriteLine($"Error operacional: {response.Mensaje}");
                }
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción en BL: {ex.Message}");
                return new Apiresponse<List<CtgPais>>
                {
                    Exito = false,
                    Mensaje = "Error crítico en la capa de negocio.",
                    data = new List<CtgPais>()
                };
            }


        }


        public async Task<Apiresponse<List<CtgEstados>>> CtgEstados()
        {
            try
            {
                var response = await CtgDAL.CtgEstados();
                if (response.Exito)
                {
                    Console.WriteLine("Listado de usuarios obtenido exitosamente.");
                }
                else
                {
                    Console.WriteLine($"Error operacional: {response.Mensaje}");
                }
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción en BL: {ex.Message}");
                return new Apiresponse<List<CtgEstados>>
                {
                    Exito = false,
                    Mensaje = "Error crítico en la capa de negocio.",
                    data = new List<CtgEstados>()
                };
            }




        }


        public async Task<Apiresponse<List<CtgUrgencia>>> CtgUrgencia()
        {
            try
            {
                var response = await CtgDAL.CtgUrgencia();
                if (response.Exito)
                {
                    Console.WriteLine("Listado de usuarios obtenido exitosamente.");
                }
                else
                {
                    Console.WriteLine($"Error operacional: {response.Mensaje}");
                }
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción en BL: {ex.Message}");
                return new Apiresponse<List<CtgUrgencia>>
                {
                    Exito = false,
                    Mensaje = "Error crítico en la capa de negocio.",
                    data = new List<CtgUrgencia>()
                };
            }
        }
        public async Task<Apiresponse<List<CtgServicios>>> CtgServicios()
        {
            try
            {
                var response = await CtgDAL.CtgServicios();
                if (response.Exito)
                {
                    Console.WriteLine("Listado de usuarios obtenido exitosamente.");
                }
                else
                {
                    Console.WriteLine($"Error operacional: {response.Mensaje}");
                }
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción en BL: {ex.Message}");
                return new Apiresponse<List<CtgServicios>>
                {
                    Exito = false,
                    Mensaje = "Error crítico en la capa de negocio.",
                    data = new List<CtgServicios>()
                };
            }

        }
    }
}