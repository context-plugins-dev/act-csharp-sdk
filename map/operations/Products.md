<!-- Generated file — do not edit; regenerated with the SDK. -->

# Products — operations

Accessor: `client.Products` · Source: `src/Act/Api/Products.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ProductsDelete8Eb4A086

- **Signature**: `ProductsDelete8Eb4A086(ProductsDelete8Eb4A086Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ProductsDelete8Eb4A086Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProductsDelete8Eb4A086Request` | `src/Act/Requests/Products/ProductsDelete8Eb4A086Request.cs` |
| `ProductsDelete8Eb4A086Error` | `src/Act/Errors/ProductsDelete8Eb4A086Error.cs` |

### ProductsGet00075A29

- **Signature**: `ProductsGet00075A29(ProductsGet00075A29Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsProductsProduct`
- **Error**: `ApiException<ProductsGet00075A29Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProductsGet00075A29Request` | `src/Act/Requests/Products/ProductsGet00075A29Request.cs` |
| `ActWebApiModelsProductsProduct` | `src/Act/Models/ActWebApiModelsProductsProduct.cs` |
| `ProductsGet00075A29Error` | `src/Act/Errors/ProductsGet00075A29Error.cs` |

### ProductsGetC9A89283

- **Signature**: `ProductsGetC9A89283(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsProductsProduct>`
- **Error**: `ApiException<ProductsGetC9A89283Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsProductsProduct` | `src/Act/Models/ActWebApiModelsProductsProduct.cs` |
| `ProductsGetC9A89283Error` | `src/Act/Errors/ProductsGetC9A89283Error.cs` |

### ProductsPatch779E4Af5

- **Signature**: `ProductsPatch779E4Af5(ProductsPatch779E4Af5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Returns**: `ActWebApiModelsProductsProduct`
- **Error**: `ApiException<ProductsPatch779E4Af5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProductsPatch779E4Af5Request` | `src/Act/Requests/Products/ProductsPatch779E4Af5Request.cs` |
| `ActWebApiModelsProductsProduct` | `src/Act/Models/ActWebApiModelsProductsProduct.cs` |
| `ProductsPatch779E4Af5Error` | `src/Act/Errors/ProductsPatch779E4Af5Error.cs` |

### ProductsPost37Ad3De4

- **Signature**: `ProductsPost37Ad3De4(ProductsPost37Ad3De4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsProductsProduct`
- **Error**: `ApiException<ProductsPost37Ad3De4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProductsPost37Ad3De4Request` | `src/Act/Requests/Products/ProductsPost37Ad3De4Request.cs` |
| `ActWebApiModelsProductsProduct` | `src/Act/Models/ActWebApiModelsProductsProduct.cs` |
| `ProductsPost37Ad3De4Error` | `src/Act/Errors/ProductsPost37Ad3De4Error.cs` |

### ProductsPut90182304

- **Signature**: `ProductsPut90182304(ProductsPut90182304Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Returns**: `ActWebApiModelsProductsProduct`
- **Error**: `ApiException<ProductsPut90182304Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProductsPut90182304Request` | `src/Act/Requests/Products/ProductsPut90182304Request.cs` |
| `ActWebApiModelsProductsProduct` | `src/Act/Models/ActWebApiModelsProductsProduct.cs` |
| `ProductsPut90182304Error` | `src/Act/Errors/ProductsPut90182304Error.cs` |

