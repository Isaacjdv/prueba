using Microsoft.AspNetCore.Mvc;
using Front_Login.Models;
using System.Text.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;

public class DoctorController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _options;

    public DoctorController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("ApiSalud");
        _options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    // [GET] /Doctor
    public async Task<IActionResult> Index()
    {
        List<Doctor> doctores = new List<Doctor>();
        try
        {
            // 1. Cargar Doctores
            var responseDoc = await _httpClient.GetAsync("doctor");
            if (responseDoc.IsSuccessStatusCode)
            {
                var jsonStringDoc = await responseDoc.Content.ReadAsStringAsync();
                doctores = JsonSerializer.Deserialize<List<Doctor>>(jsonStringDoc, _options) ?? new List<Doctor>();
            }
            else
            {
                ViewBag.Error = $"Error al obtener doctores: {responseDoc.StatusCode}.";
            }

            // --- NUEVO ---
            // 2. Cargar Especialidades y pasarlas a la Vista (para los dropdowns de edición)
            var responseEsp = await _httpClient.GetAsync("especialidad");
            if (responseEsp.IsSuccessStatusCode)
            {
                var jsonStringEsp = await responseEsp.Content.ReadAsStringAsync();
                var especialidades = JsonSerializer.Deserialize<List<Especialidad>>(jsonStringEsp, _options) ?? new List<Especialidad>();
                // Pasamos la lista completa de especialidades a la vista
                ViewBag.EspecialidadesLista = especialidades;
            }
            else
            {
                ViewBag.EspecialidadesLista = new List<Especialidad>();
                ViewBag.Error += " Error al cargar especialidades.";
            }
            // --- FIN NUEVO ---
        }
        catch (HttpRequestException ex)
        {
            ViewBag.Error = $"Error de conexión con la API: {ex.Message}";
            ViewBag.EspecialidadesLista = new List<Especialidad>();
        }
        return View(doctores);
    }

    // [GET] /Doctor/Create
    // (Esta acción se mantiene igual, para el formulario de CREAR)
    public async Task<IActionResult> Create()
    {
        await CargarEspecialidadesViewBag();
        var model = new Doctor { FkIdEspecialidad = new Especialidad() };
        return View(model);
    }

    // [POST] /Doctor/Create
    // (Esta acción se mantiene igual)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] Doctor doctor)
    {
        doctor.EstadoDoctor = "Activo";
        try
        {
            string jsonDoctor = JsonSerializer.Serialize(doctor, _options);
            var content = new StringContent(jsonDoctor, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("doctor", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                string errorApi = await response.Content.ReadAsStringAsync();
                ViewBag.Error = $"Error al guardar en la API ({response.StatusCode}): {errorApi}";
                await CargarEspecialidadesViewBag();
                return View(doctor);
            }
        }
        catch (HttpRequestException ex)
        {
            ViewBag.Error = $"Error de conexión con la API: {ex.Message}";
            await CargarEspecialidadesViewBag();
            return View(doctor);
        }
    }


    // --- NUEVO: ACTUALIZAR (vía AJAX) ---
    // [POST] /Doctor/Update
    // Esta acción es llamada por el botón "Guardar" de la fila
    [HttpPost]
    public async Task<IActionResult> Update([FromBody] Doctor doctor)
    {
        if (doctor == null || doctor.IdDoctor == 0)
        {
            return Json(new { success = false, message = "Datos inválidos." });
        }

        // Asumimos que la API de Java (POST /api/doctor)
        // puede manejar una actualización si el ID está presente.
        try
        {
            string jsonDoctor = JsonSerializer.Serialize(doctor, _options);
            var content = new StringContent(jsonDoctor, Encoding.UTF8, "application/json");

            // Usamos el MISMO endpoint POST de creación, pero enviando el ID.
            // La API de Spring Data JPA (save) debería manejar la actualización.
            var response = await _httpClient.PostAsync("doctor", content);

            if (response.IsSuccessStatusCode)
            {
                // Devolvemos el doctor actualizado (la API lo devuelve)
                var jsonString = await response.Content.ReadAsStringAsync();
                var doctorActualizado = JsonSerializer.Deserialize<Doctor>(jsonString, _options);
                return Json(new { success = true, data = doctorActualizado });
            }
            else
            {
                string errorApi = await response.Content.ReadAsStringAsync();
                return Json(new { success = false, message = $"Error en API ({response.StatusCode}): {errorApi}" });
            }
        }
        catch (HttpRequestException ex)
        {
            return Json(new { success = false, message = $"Error de conexión: {ex.Message}" });
        }
    }

    // --- ELIMINAR (vía AJAX) ---
    // (Esta acción de la respuesta anterior sigue siendo válida)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"doctor/{id}");
            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true, message = "Doctor eliminado con éxito." });
            }
            else
            {
                string errorApi = await response.Content.ReadAsStringAsync();
                return Json(new { success = false, message = $"Error al eliminar en la API: {errorApi}" });
            }
        }
        catch (HttpRequestException ex)
        {
            return Json(new { success = false, message = $"Error de conexión: {ex.Message}" });
        }
    }


    // --- MÉTODO DE AYUDA (para la página Create) ---
    private async Task CargarEspecialidadesViewBag()
    {
        try
        {
            var response = await _httpClient.GetAsync("especialidad");
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var especialidades = JsonSerializer.Deserialize<List<Especialidad>>(jsonString, _options) ?? new List<Especialidad>();
                ViewBag.Especialidades = new SelectList(especialidades, "IdEspecialidad", "NombreEspecialidad");
            }
            else
            {
                ViewBag.Especialidades = new SelectList(new List<Especialidad>(), "IdEspecialidad", "NombreEspecialidad");
            }
        }
        catch
        {
            ViewBag.Especialidades = new SelectList(new List<Especialidad>(), "IdEspecialidad", "NombreEspecialidad");
        }
    }
}

