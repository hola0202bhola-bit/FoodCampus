using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using FoodCampus.Infrastructure.DependencyInjection;
using FoodCampus.Application.DependencyInjection;
using FoodCampus.Core.UseCases;
using FoodCampus.Core.Entities;
using FoodCampus.Application;

// 1. Initializing Environment and Configuration
var builder = Host.CreateApplicationBuilder(args);
bool isDevelopment = builder.Environment.IsDevelopment();

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);

if (isDevelopment)
{
    builder.Configuration.AddUserSecrets<AppOrchestrator>(optional: true);
}

// 2. Registering Layers
builder.Services.AddDataInfrastructure(builder.Configuration);
builder.Services.AddApplicationUseCases();
builder.Services.AddSingleton<AppOrchestrator>();

using IHost host = builder.Build();

// 3. Starting Interactive UI Orchestrator
var orchestrator = host.Services.GetRequiredService<AppOrchestrator>();
await orchestrator.RunAsync(CancellationToken.None);

/// <summary>
/// CLI Interface Orchestrator with modern C# 14 syntax.
/// </summary>
public partial class AppOrchestrator(IServiceProvider serviceProvider)
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public async ValueTask RunAsync(CancellationToken ct)
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("""
                =================================================
                          FOOD CAMPUS CLI - .NET 10
                =================================================
                1. Consultar todos los Restaurantes
                2. Consultar todos los Pedidos
                3. Consultar Restaurante por ID
                4. Consultar Pedido por ID
                5. Registrar nuevo Pedido
                6. Consultar Historial (Resumen)
                7. Registrar nuevo Restaurante
                8. Salir
                =================================================
                """);
            
            int choice = ConsoleInputHelper.GetInt("Seleccione una opción");

            using var scope = _serviceProvider.CreateScope();
            var provider = scope.ServiceProvider;

            try
            {
                switch (choice)
                {
                    case 1:
                        await ShowAllRestaurantes(provider, ct);
                        break;
                    case 2:
                        await ShowAllPedidos(provider, ct);
                        break;
                    case 3:
                        await ShowRestauranteById(provider, ct);
                        break;
                    case 4:
                        await ShowPedidoById(provider, ct);
                        break;
                    case 5:
                        await RegisterNewPedido(provider, ct);
                        break;
                    case 6:
                        await ShowOrderHistory(provider, ct);
                        break;
                    case 7:
                        await RegisterNewRestaurante(provider, ct);
                        break;
                    case 8:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de negocio: {ex.Message}");
            }

            if (!exit)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

    private async Task RegisterNewRestaurante(IServiceProvider provider, CancellationToken ct)
    {
        Console.WriteLine("\n--- REGISTRO DE NUEVO RESTAURANTE ---");
        string nombre = ConsoleInputHelper.GetString("Nombre del Restaurante (máx 15 chars)", 15);
        
        int numEspecialidades = ConsoleInputHelper.GetInt("¿Cuántas especialidades tiene el restaurante?");
        var listaEspecialidades = new List<string>();
        for (int i = 0; i < numEspecialidades; i++)
        {
            // Permitimos hasta 50 caracteres para cada especialidad individual
            listaEspecialidades.Add(ConsoleInputHelper.GetString($"Especialidad {i + 1}", 50));
        }
        
        string especialidadStr = string.Join(", ", listaEspecialidades);
        if (especialidadStr.Length > 50)
        {
            especialidadStr = especialidadStr.Substring(0, 50);
            Console.WriteLine($"[AVISO] La cadena de especialidades combinada excedía 50 caracteres y ha sido truncada a: {especialidadStr}");
        }

        // Para simplificar en consola, usamos la fecha actual con la hora deseada
        Console.WriteLine("Horario (formato HH:mm):");
        string aperturaStr = ConsoleInputHelper.GetString("Hora de Apertura");
        string cierreStr = ConsoleInputHelper.GetString("Hora de Cierre");

        var restaurante = new Restaurante(0, nombre)
        {
            Especialidad = especialidadStr,
            HorarioApertura = DateTime.Parse($"2025-01-01 {aperturaStr}"),
            HorarioCierre = DateTime.Parse($"2025-01-01 {cierreStr}")
        };

        var useCase = provider.GetRequiredService<ICreateRestauranteUseCase>();
        int newId = await useCase.ExecuteAsync(restaurante, ct);
        
        Console.WriteLine($"\nÉXITO: Restaurante '{nombre}' registrado con ID: {newId}");
    }

    private async Task ShowAllRestaurantes(IServiceProvider provider, CancellationToken ct)
    {
        var useCase = provider.GetRequiredService<IGetAllRestaurantesUseCase>();
        Console.WriteLine("\n--- LISTADO DE RESTAURANTES ---");
        await foreach (var r in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"ID: {r.RestauranteID} | Nombre: {r.NombreRestaurante} | Especialidad: {r.Especialidad ?? "N/A"}");
        }
    }

    private async Task ShowAllPedidos(IServiceProvider provider, CancellationToken ct)
    {
        var useCase = provider.GetRequiredService<IFetchAllPedidosUseCase>();
        Console.WriteLine("\n--- LISTADO DE PEDIDOS ---");
        await foreach (var p in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"ID: {p.PedidoID} | Usuario: {p.UsuarioID} | Total: ${p.TotalOrden:F2} | Estatus: {p.Estatus}");
        }
    }

    private async Task ShowRestauranteById(IServiceProvider provider, CancellationToken ct)
    {
        int id = ConsoleInputHelper.GetInt("ID del Restaurante");
        var useCase = provider.GetRequiredService<IGetRestauranteByIdUseCase>();
        var r = await useCase.ExecuteAsync(id, ct);

        if (r is null) Console.WriteLine("Restaurante no encontrado.");
        else Console.WriteLine($"Nombre: {r.NombreRestaurante}\nEspecialidad: {r.Especialidad}\nHorario: {r.HorarioApertura:t} - {r.HorarioCierre:t}");
    }

    private async Task ShowPedidoById(IServiceProvider provider, CancellationToken ct)
    {
        int id = ConsoleInputHelper.GetInt("ID del Pedido");
        var useCase = provider.GetRequiredService<IFetchPedidoByIdUseCase>();
        var p = await useCase.ExecuteAsync(id, ct);

        if (p is null) Console.WriteLine("Pedido no encontrado.");
        else 
        {
            Console.WriteLine($"Pedido ID: {p.PedidoID} | Usuario: {p.UsuarioID} | Estatus: {p.Estatus}");
            Console.WriteLine("Detalles:");
            foreach (var d in p.Detalles)
                Console.WriteLine($"  - Platillo ID: {d.PlatilloID} | Cant: {d.Cantidad} | Subtotal: ${d.TotalDetalle:F2}");
            Console.WriteLine($"TOTAL ORDEN: ${p.TotalOrden:F2}");
        }
    }

    private async Task RegisterNewPedido(IServiceProvider provider, CancellationToken ct)
    {
        Console.WriteLine("\n--- REGISTRO DE NUEVO PEDIDO ---");
        
        int restauranteId = ConsoleInputHelper.GetInt("ID del Restaurante");
        
        // Buscar información del restaurante seleccionado
        var getRestauranteUseCase = provider.GetRequiredService<IGetRestauranteByIdUseCase>();
        var restaurante = await getRestauranteUseCase.ExecuteAsync(restauranteId, ct);

        if (restaurante == null)
        {
            Console.WriteLine($"Error: No se encontró un restaurante con el ID {restauranteId}.");
            return;
        }

        long userId = ConsoleInputHelper.GetLong("ID de Usuario");

        // Costo de envío se pone en 0 por defecto ya que no se pide
        var newPedido = new Pedido(0, userId, restauranteId) { CostoEnvio = 0 };

        bool addingDetails = true;
        while (addingDetails)
        {
            Console.WriteLine($"\n--- Agregando comida para: {restaurante.NombreRestaurante} (Especialidad: {restaurante.Especialidad ?? "N/A"}) ---");
            string nombreComida = ConsoleInputHelper.GetString("Nombre de lo que va a pedir", 50);
            decimal unitPrice = ConsoleInputHelper.GetDecimal("Precio Unitario");
            int cantidad = ConsoleInputHelper.GetInt("Cantidad");

            var detail = new DetallePedido(0, 0, nombreComida, unitPrice) { Cantidad = cantidad };
            newPedido.Detalles.Add(detail);

            Console.Write("¿Desea agregar otra comida? (s/n): ");
            addingDetails = Console.ReadLine()?.ToLower() == "s";
        }

        var useCase = provider.GetRequiredService<ICreatePedidoUseCase>();
        var result = await useCase.ExecuteAsync(newPedido, ct);
        Console.WriteLine($"\nÉXITO: Pedido registrado con el ID {result.PedidoID}. Total: ${result.TotalOrden:F2}");
    }

    private async Task ShowOrderHistory(IServiceProvider provider, CancellationToken ct)
    {
        // Reutilizamos el listado de pedidos como historial
        await ShowAllPedidos(provider, ct);
    }
}
