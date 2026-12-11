using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Tarea10App.Models;

namespace Tarea10App.Services;

public record ApiResult<T>(bool IsSuccess, T? Data, string? ErrorMessage, bool IsNoInternet = false)
{
    public static ApiResult<T> Success(T data) => new(true, data, null, false);
    public static ApiResult<T> Failure(string message, bool isNoInternet = false) => new(false, default, message, isNoInternet);
}

public interface IUserApiService
{
    Task<ApiResult<List<User>>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<ApiResult<User>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult<User>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
}

public sealed class UserApiService : IUserApiService
{
    private const string BaseUrl = "https://jsonplaceholder.typicode.com/";
    private readonly HttpClient _httpClient;
    private readonly IConnectivityService _connectivityService;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public UserApiService(HttpClient httpClient, IConnectivityService connectivityService)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress ??= new Uri(BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
        _connectivityService = connectivityService;
    }

    public Task<ApiResult<List<User>>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        return ExecuteRequestAsync(
            () => _httpClient.GetAsync("users", cancellationToken),
            async response =>
            {
                var users = await response.Content.ReadFromJsonAsync<List<User>>(_jsonOptions, cancellationToken);
                return users ?? [];
            });
    }

    public Task<ApiResult<User>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return ExecuteRequestAsync(
            () => _httpClient.GetAsync($"users/{id}", cancellationToken),
            async response =>
            {
                var user = await response.Content.ReadFromJsonAsync<User>(_jsonOptions, cancellationToken);
                return user ?? throw new InvalidOperationException("Respuesta vacía del servidor.");
            });
    }

    public Task<ApiResult<User>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        return ExecuteRequestAsync(
            () => _httpClient.PostAsJsonAsync("users", request, _jsonOptions, cancellationToken),
            async response =>
            {
                var created = await response.Content.ReadFromJsonAsync<User>(_jsonOptions, cancellationToken);
                return created ?? throw new InvalidOperationException("Respuesta vacía al crear usuario.");
            });
    }

    private async Task<ApiResult<T>> ExecuteRequestAsync<T>(
        Func<Task<HttpResponseMessage>> sendRequest,
        Func<HttpResponseMessage, Task<T>> parseResponse)
    {
        // Verificación previa obligatoria antes de cada petición HTTP
        if (!_connectivityService.IsConnected || Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            return ApiResult<T>.Failure(
                "Sin conexión a internet. Verifica tu Wi-Fi o datos móviles antes de intentar nuevamente.",
                isNoInternet: true);
        }

        try
        {
            using var response = await sendRequest();

            if (response.StatusCode != HttpStatusCode.OK && response.StatusCode != HttpStatusCode.Created)
            {
                int statusCode = (int)response.StatusCode;
                return ApiResult<T>.Failure($"Error del servidor (Código {statusCode}). Intenta más tarde.");
            }

            var data = await parseResponse(response);
            return ApiResult<T>.Success(data);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Failure("No se pudo conectar con el servidor. Revisa tu red.");
        }
        catch (TaskCanceledException)
        {
            return ApiResult<T>.Failure("La solicitud tardó demasiado (tiempo de espera agotado).");
        }
        catch (Exception ex)
        {
            return ApiResult<T>.Failure($"Ocurrió un error inesperado: {ex.Message}");
        }
    }
}

