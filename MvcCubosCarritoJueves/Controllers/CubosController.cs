using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcCoreSessionEmpleados.Extensions;
using MvcCubosCarritoJueves.Models;
using MvcCubosCarritoJueves.Repositories;
using MvcNetCoreUtilidades.Helpers;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Threading.Tasks;

namespace MvcCubosCarritoJueves.Controllers
{
    public class CubosController : Controller
    {
        private HelperPathProvider helper;
        private RepositoryCubos repo;
        private IMemoryCache memoryCache;
        public CubosController(
            RepositoryCubos repo, 
            HelperPathProvider helper,
            IMemoryCache memoryCache
            )
        {
            this.repo = repo;
            this.helper = helper;
            this.memoryCache = memoryCache;
        }
        public async Task<IActionResult> Index(int? idSession, int? idCache)
        {
            if (idCache != null)
            {
                //COMO ESTOY ALMACENANDO EN CACHE VAMOS A GUARDAR
                //DIRECATMENTE LOS OBETOS EN LUGAR DE LOS IDS
                List<Cubos> cubosFavoritos;
                if (this.memoryCache.Get("FAVORITOS") == null)
                {
                    //NO EXISTE NADA EN CACHE
                    cubosFavoritos = new List<Cubos>();
                }
                else
                {
                    //RECUPERAMOS EL CACHE
                    cubosFavoritos =
                        this.memoryCache.Get<List<Cubos>>("FAVORITOS");
                }
                //BUSCAMOS AL EMPLEADO PARA GUARDARLO
                Cubos empleado = await this.repo.FindCuboAsync(idCache.Value);
                cubosFavoritos.Add(empleado);
                this.memoryCache.Set("FAVORITOS", cubosFavoritos);
            }
            if (idSession != null)
            {
                //ALMACENAMOS LO MINIMO...
                List<int> idsCubosList;
                if (HttpContext.Session.GetObject<List<int>>
                    ("IDSCUBOS") != null)
                {
                    //RECUPERAMOS LA COLECCION
                    idsCubosList =
                        HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
                }
                else
                {
                    //CREAMOS LA COLECCION
                    idsCubosList = new List<int>();
                }
                //ALMACENAMOS EL ID DEL Cubo
                idsCubosList.Add(idSession.Value);
                //ALMACENAMOS EN SESSION LOS DATOS
                HttpContext.Session.SetObject("IDSCUBOS", idsCubosList);
            }
            List<Cubos> cubos = await this.repo.GetCubosAsync();
            return View(cubos);
        }
        
        public async Task<IActionResult> VerCubosSession(int? delete)
        {
            List<int> idsCubosList =
                HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if (delete != null)
            {
                idsCubosList.Remove(delete.Value);
                //si no tenemos cubos en session nuestra coleccion
                //existe y se queda en 0
                //elimnamos session
                if (idsCubosList.Count == 0)
                {
                    HttpContext.Session.Remove("IDSCUBOS");
                }
                else
                {
                    //actualizamos la session
                    HttpContext.Session.SetObject("IDSCUBOS", idsCubosList);
                }
            }
            List<Cubos> cubos = await this.repo.GetCubosSessionAsync(idsCubosList);
            return View(cubos);
        }
        [HttpPost]
        public async Task<IActionResult> VerCubosSession()
        {
            List<int> idsCubosList =
                HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            List<Cubos> cubos = await this.repo.GetCubosSessionAsync(idsCubosList);
            foreach (Cubos cubo in cubos)
            {
                Compra compra = new Compra()
                {
                    IdCompra = await this.repo.GetLastIdCompraAsync() + 1,
                    IdCubo = cubo.IdCubo,
                    Precio = cubo.Precio,
                    Cantidad = 1,
                    FechaPedido = DateTime.Now
                };
                await this.repo.CreateCompraAsync(compra);
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> CubosFavoritos(int? ideliminar)
        {
            if (ideliminar != null)
            {
                List<Cubos> cubosFavoritos = this.memoryCache.Get<List<Cubos>>("FAVORITOS");
                //Buscamos al cubo a eliminar por su id
                Cubos delete = cubosFavoritos.Find(z => z.IdCubo == ideliminar.Value);
                cubosFavoritos.Remove(delete);
                if (cubosFavoritos.Count == 0)
                {
                    this.memoryCache.Remove("FAVORITOS");
                }
            }
            return View();
        }
        public async Task<IActionResult> Details(int id)
        {
            Cubos cubo = await this.repo.FindCuboAsync(id);
            return View(cubo);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Cubos cubo, IFormFile fichero)
        {
            string fileName = fichero.FileName;
            cubo.Imagen = fileName;
            string path =
                this.helper.MapPath(fileName, Folders.Images);

            //PARA SUBIR FICHEROS SE UTILIZA Stream
            using (Stream stream = new FileStream(path, FileMode.Create))
            {
                await fichero.CopyToAsync(stream);
            }
            string urlPath = this.helper.MapUrlPath(fileName, Folders.Images);
            
            await this.repo.CreateCuboAsync(cubo);
            return RedirectToAction("Details", new { id = cubo.IdCubo });
        }
        public async Task<IActionResult> Edit(int id)
        {
            Cubos cubo = await this.repo.FindCuboAsync(id);
            return View(cubo);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Cubos cubo)
        {
            await this.repo.UpdateCuboAsync(cubo);
            return RedirectToAction("Index");
        }
    }
}
