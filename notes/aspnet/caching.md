
# **Application Performance Engineering – Caching in ASP.NET Core**

**Theme:** From slow applications to high-performance applications\
**Application:** E-Commerce Platform\
**Technology:** ASP.NET Core 10, C#, REST APIs, Redis\
**Mentor:** Ravi Tambade\
**Learning approach:** First principles → problem understanding → implementation → measurement → optimization

# **1. The Story: Why Is Our E-Commerce Application Slow?**

Imagine Transflower students have developed an E-Commerce application. Customers can:

- Browse products
- Search products
- View product details
- Check inventory
- Add items to cart
- Place orders
- View order history

Initially, everything works correctly. But as the number of customers increases, a new problem appears.

During a sale:

- 10 customers visit the application.
- 100 customers visit the application.
- 1,000 customers visit the application.
- 10,000 customers visit the application.

The application starts responding slowly.

Customers experience:

- Slow product listing
- Slow search
- Delayed product details
- Timeouts
- Database overload
- High CPU utilization
- Increased memory consumption

The question for a software engineer is:

> Should we immediately increase the number of servers?

Not necessarily. Before scaling infrastructure, we must understand **where the time is being spent**.

# **2. Understanding Application Performance**

An application request may travel through several components.

```
Customer
   |
   v
React Application
   |
   v
ASP.NET Core API
   |
   v
Service Layer
   |
   v
Repository Layer
   |
   v
Database
   |
   v
Response
```

Every component contributes to response time.

For example:

| Component          | Time       |
| ------------------ | ---------- |
| React request      | 5 ms       |
| API processing     | 10 ms      |
| Service processing | 15 ms      |
| Database query     | 250 ms     |
| Serialization      | 10 ms      |
| Network            | 30 ms      |
| **Total**          | **320 ms** |

If the database query is responsible for 250 ms, optimizing a 10 ms operation is not the best first step.

### **Mentor principle**

> Measure first. Optimize the bottleneck. Measure again.

# **3. What Is Caching?**

Caching means storing a copy of frequently accessed data temporarily in a faster storage location so that future requests can retrieve it without repeating expensive operations.

Consider a customer browsing a product catalog.

```
Customer
   |
   v
GET /api/products
   |
   v
Products Database
   |
   v
Return 5,000 products
```

Every request executes the same database query. But product information does not change every second. Why should the database repeatedly perform the same work? Instead:

```
First Request
     |
     v
Database Query
     |
     v
Store Result in Cache
     |
     v
Return Response
```

Subsequent requests:

```
Second Request
     |
     v
Check Cache
     |
     v
Cache HIT
     |
     v
Return Cached Response
```

The database is not accessed for every request.

# **4. Cache Terminology**

## **Cache Hit**

Requested data is found in the cache.

```
Application
    |
    v
Cache
    |
    +---- Data Found ----> Return Data
```

## **Cache Miss**

Requested data is not available in the cache.

```
Application
    |
    v
Cache
    |
    +---- Data Not Found
              |
              v
           Database
              |
              v
          Store Cache
              |
              v
          Return Data
```

## **Cache Eviction**

Removing cached data because:

- Expiration time has passed
- Cache capacity is exceeded
- Data is explicitly invalidated
- Memory pressure occurs

## **Cache Expiration**

Cached data is retained only for a configured duration.

Example:

```
Product Cache TTL = 5 minutes
```

After expiration, the next request may retrieve fresh data from the database.

# **5. Different Types of Caching**

Caching is not one single technique. ASP.NET Core applications can use multiple layers of caching depending on the type of data and the performance requirement.

### **Caching Evolution**

1. Browser / HTTP caching
2. Output caching
3. In-memory data caching
4. Distributed caching
5. Redis caching
6. Advanced cache strategies

| Caching Technique    | What Is Cached?                     | Typical Use              |
| -------------------- | ----------------------------------- | ------------------------ |
| Browser / HTTP Cache | HTTP responses                      | Static files, images     |
| Output Cache         | API/HTTP response                   | Product catalog endpoint |
| In-Memory Cache      | Application data                    | Categories, settings     |
| Distributed Cache    | Shared application data             | Product information      |
| Redis Cache          | Shared data in Redis                | Shopping cart, catalog   |
| Session              | User-specific state                 | Shopping journey         |
| CDN Cache            | Static or cacheable content at edge | Images, CSS, JS          |

# **6. Caching Strategy for Our E-Commerce Application**

Before implementing caching, let's classify our data.

| Data                 | Change Frequency        | Caching Strategy         |
| -------------------- | ----------------------- | ------------------------ |
| Product categories   | Rare                    | Long TTL                 |
| Product descriptions | Occasional              | Output/data cache        |
| Product images       | Rare                    | CDN/browser cache        |
| Product prices       | Periodic                | Short TTL / invalidation |
| Inventory quantity   | Frequent                | Short TTL or no cache    |
| Shopping cart        | User changes frequently | Redis                    |
| User session         | Session dependent       | Distributed session      |
| Order status         | Changes periodically    | Short TTL / invalidation |
| Shipping policies    | Rare                    | Long TTL / RAG cache     |
| Search results       | Dynamic                 | Short TTL                |

### **Important design question**

Should we cache everything?  **No.**

Caching is a trade-off between:

- Performance
- Freshness
- Memory
- Complexity
- Consistency

For example, caching product descriptions for 10 minutes may be acceptable. Caching inventory quantity for 10 minutes may be dangerous.

Imagine:

```
Cached Inventory = 10

Customer A buys 8 products.

Actual Inventory = 2

Cache still says = 10
```

A second customer may purchase products that are no longer available.

Therefore:

> Cache data according to its business meaning, not merely because caching is technically possible.

# **7. HTTP Output Caching – Cache the Entire Response**

Output caching stores the generated HTTP response. Instead of executing the complete API pipeline for every request, ASP.NET Core can serve a previously generated response when the request matches an eligible cache entry.

## **Scenario: Product Catalog**

Endpoint:

```
GET /api/products
```

This API:

1. Receives request
2. Executes controller
3. Calls service
4. Calls repository
5. Queries database
6. Serializes JSON
7. Returns response

If 1,000 customers request the same product catalog, we may be repeating this entire process.

### **Without Output Caching**

```
Request 1 ---> API ---> Service ---> DB ---> Response
Request 2 ---> API ---> Service ---> DB ---> Response
Request 3 ---> API ---> Service ---> DB ---> Response
Request 4 ---> API ---> Service ---> DB ---> Response
```

### **With Output Caching**

```
Request 1 ---> API ---> Service ---> DB ---> Response
                              |
                              v
                       Store Response
                              |
                              v
Request 2 ----------------> Cache
                              |
                              v
                         Cached JSON

Request 3 ----------------> Cache
                              |
                              v
                         Cached JSON
```

## **8. Implement Output Caching in ASP.NET Core 10**

### **Step 1: Create Web API**

```
dotnet new webapi -n EcommerceApi
cd EcommerceApi
```

### **Step 2: Register Output Caching**

In `Program.cs`:

```
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOutputCache(options =>
{
    options.AddBasePolicy(policy =>
        policy.Expire(TimeSpan.FromSeconds(30)));
});

var app = builder.Build();

app.UseOutputCache();

app.MapControllers();

app.Run();
```

### **Understanding the configuration**

```
builder.Services.AddOutputCache();
```

Registers output caching services.

```
app.UseOutputCache();
```

Enables the output caching middleware. The middleware must be positioned appropriately in the request pipeline.

## **9. Apply Output Cache to Products API**

```
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    [OutputCache(Duration = 60)]
    public IActionResult GetAll()
    {
        var products = new[]
        {
            new { Id = 1, Name = "Laptop", Price = 65000 },
            new { Id = 2, Name = "Mouse", Price = 800 },
            new { Id = 3, Name = "Keyboard", Price = 1500 }
        };

        return Ok(products);
    }
}
```

### **What happens?**

First request:

```
GET /api/products
```

The controller executes and returns JSON. ASP.NET Core caches the eligible response. Second request within 60 seconds:

```
GET /api/products
```

The cached response can be returned without re-executing the controller endpoint.

### **Output cache lifecycle**

```
                 GET /api/products
                         |
                         v
                  Output Cache
                         |
                 +-------+-------+
                 |               |
                 v               v
               HIT             MISS
                 |               |
                 v               v
          Return Response    Execute API
                                 |
                                 v
                              Database
                                 |
                                 v
                              Response
                                 |
                                 v
                            Store Cache
```

# **10. Output Caching with Query Parameters**

Our e-commerce application supports product filtering.

```
GET /api/products?category=laptop
GET /api/products?category=mobile
GET /api/products?category=accessories
```

Each request represents different content.

The cache must distinguish the requests appropriately.

```
Cache Key

/api/products?category=laptop
/api/products?category=mobile
/api/products?category=accessories
```

### **Example using a policy**

```
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("ProductCatalog", policy =>
        policy.Expire(TimeSpan.FromSeconds(60))
              .SetVaryByQuery("category"));
});
```

Controller:

```
[HttpGet]
[OutputCache(PolicyName = "ProductCatalog")]
public IActionResult GetByCategory(string category)
{
    // Query products based on category
    return Ok();
}
```

The output cache can vary according to the query parameter.

### **Additional cache variation**

Depending on the API, cache entries may need to vary by:

- Query parameters
- Route parameters
- Headers
- Other configured dimensions

### **Important security concern**

Do not cache personalized responses in a shared cache without correctly separating the cache entries and considering authorization.

For example:

```
GET /api/orders
```

The result for User A must never be returned to User B.

# **11. Data Caching – Cache Objects Instead of HTTP Responses**

Sometimes we don't want to cache the entire API response. We may want to cache business data. For example:

```
Product ID = 101

Product Name = Laptop
Price = 65000
Category = Electronics
```

The data may be used by multiple APIs.

```
Products API
       |
       v
Product Service
       |
       v
Product Repository
       |
       v
Cache
       |
       v
Database
```

This is called data caching. The service checks the cache before querying the database.

# **12. In-Memory Caching**

`IMemoryCache` stores data in the application's memory.

### **Characteristics**

- Very fast
- Stored in application process memory
- Simple to implement
- No external infrastructure required
- Cache is not shared between application instances
- Cache is lost when the application restarts

### **Scenario**

Our Products API runs on one server.

```
ASP.NET Core Application
          |
          v
      IMemoryCache
          |
          v
       Database
```

## **13. Implement IMemoryCache**

### **Step 1: Register memory cache**

```
builder.Services.AddMemoryCache();
```

### **Step 2: Inject it into service**

```
using Microsoft.Extensions.Caching.Memory;

public class ProductService
{
    private readonly IMemoryCache _cache;

    public ProductService(IMemoryCache cache)
    {
        _cache = cache;
    }
}
```

### **Step 3: Implement cache-aside pattern**

```
public async Task<Product?> GetProductByIdAsync(int id)
{
    string cacheKey = $"product:{id}";

    if (_cache.TryGetValue(cacheKey, out Product? product))
    {
        Console.WriteLine("Cache HIT");
        return product;
    }

    Console.WriteLine("Cache MISS");

    product = await _repository.GetByIdAsync(id);

    if (product is not null)
    {
        _cache.Set( cacheKey,  product, TimeSpan.FromMinutes(5));
    }

    return product;
}
```

### **Flow**

```
GetProductById(101)
        |
        v
    Try Cache
        |
    +---+---+
    |       |
   HIT     MISS
    |       |
    v       v
 Return   Database
 Product    |
            v
        Cache Data
            |
            v
        Return Data
```

This is known as **Cache-Aside** or **Lazy Loading**.

# **14. Cache-Aside Pattern**

Cache-Aside is one of the most common caching strategies.

### **Read Flow**

```
Application
    |
    v
Check Cache
    |
    +---- HIT ----> Return Cached Data
    |
    +---- MISS
             |
             v
          Database
             |
             v
        Retrieve Data
             |
             v
         Store Cache
             |
             v
        Return Result
```

The application is responsible for:

1. Checking the cache
2. Retrieving from the database when cache misses
3. Updating the cache
4. Returning the result

### **Why is it called Cache-Aside?**

The application accesses the cache separately from the primary data store. The cache sits beside the application. It is not automatically responsible for every database operation.

# **15. Cache Expiration Strategies**

Caching creates a new responsibility. 

**How do we make sure cached data is not stale?**

Consider a product price.

```
Database Price = ₹65,000
Cache Price    = ₹65,000
```

The business updates the price:

```
Database Price = ₹62,000
Cache Price    = ₹65,000
```

The customer sees an outdated price. We need a cache expiration and invalidation strategy.

## **Absolute Expiration**

Cache expires at a fixed time after insertion.

```
_cache.Set("product:101", product, new MemoryCacheEntryOptions
    {
        AbsoluteExpirationRelativeToNow =TimeSpan.FromMinutes(5)
    });
```

After five minutes, the entry expires regardless of whether it has been accessed.

## **Sliding Expiration**

Cache expiration is extended when the entry is accessed.

```
_cache.Set("product:101", product,
    new MemoryCacheEntryOptions
    {
        SlidingExpiration =TimeSpan.FromMinutes(2)
    });
```

If the data is accessed regularly, it may remain in cache.If it is not accessed for two minutes, it expires.

## **Combined Expiration**

We can combine sliding and absolute expiration.

```
_cache.Set( "product:101", product,
    new MemoryCacheEntryOptions
    {
        SlidingExpiration = TimeSpan.FromMinutes(2),
        AbsoluteExpirationRelativeToNow =
            TimeSpan.FromMinutes(10)
    });
```

This means:

- Frequent access may extend the sliding expiration.
- The entry will not remain cached beyond the absolute limit.

# **16. Cache Invalidation**

Cache invalidation means removing or updating cached data when the original data changes.

Suppose:

```
Product Updated
      |
      v
Database Updated
      |
      v
Invalidate Cache
      |
      v
Next Request
      |
      v
Fresh Data Retrieved
```

### **Update product example**

```
public async Task UpdateProductAsync(Product product)
{
    await _repository.UpdateAsync(product);
    string cacheKey = $"product:{product.Id}";
    _cache.Remove(cacheKey);
}
```

When a product is updated, we remove the corresponding cache entry. The next request will retrieve fresh data.

### **Mentor's advice**

> Cache invalidation is often more difficult than caching.

The challenge is not storing data. The challenge is maintaining correctness when the underlying data changes.

# **17. Distributed Caching**

Our application initially runs on one server.

```
Customer
   |
   v
ASP.NET Core Server
   |
   v
IMemoryCache
   |
   v
Database
```

Now the business grows.

We deploy three application instances.

```
                   Load Balancer
                        |
            +-----------+-----------+
            |           |           |
            v           v           v
          API-1       API-2       API-3
            |           |           |
            v           v           v
       Memory Cache Memory Cache Memory Cache
```

The problem?

Each server has its own memory cache.

```
API-1 Cache: Product 101 = ₹65,000
API-2 Cache: Product 101 = ₹65,000
API-3 Cache: Product 101 = ₹62,000
```

Caches may become inconsistent. A customer requests API-1 and sees ₹65,000. Another customer requests API-3 and sees ₹62,000. We need a shared cache.

# **18. Distributed Cache**

A distributed cache is external to the individual application process and can be shared across application instances.

```
                 Load Balancer
                       |
             +---------+---------+
             |         |         |
             v         v         v
           API-1     API-2     API-3
             |         |         |
             +---------+---------+
                       |
                       v
               Distributed Cache
                       |
                       v
                    Database
```

Advantages:

- Shared cache
- Multiple API instances can use the same data
- Cache survives application process restarts
- Supports horizontally scaled systems
- Reduces repeated database operations

Common distributed cache technologies include:

- Redis
- SQL Server distributed cache
- Other distributed cache implementations

# **19. Redis – High-Performance Distributed Cache**

Redis is an in-memory data store commonly used for caching, session storage, messaging-related workloads, and other low-latency data access scenarios.
 

### **Redis stores data as keys and values**

```
Key                         Value

product:101                 Product JSON
product:102                 Product JSON
category:laptops            Category JSON
cart:user:1001              Cart JSON
session:user:1001           Session Data
```

Example:

```
SET product:101 "{...}"
GET product:101
```

Redis provides very fast data retrieval because it stores frequently accessed data in memory.

# **20. Redis in E-Commerce**

Redis can be used for several different business requirements.

| Use Case                          | Example Redis Key           |
| --------------------------------- | --------------------------- |
| Product caching                   | `product:101`               |
| Product list caching              | `products:category:laptops` |
| Shopping cart                     | `cart:user:1001`            |
| Session storage                   | `session:user:1001`         |
| OTP / temporary data              | `otp:user:1001`             |
| Rate limiting                     | `ratelimit:user:1001`       |
| Distributed locks                 | `lock:order:1001`           |
| Frequently accessed configuration | `config:shipping`           |

Not every use case requires Redis. We select Redis when sharing, persistence configuration, low-latency access, or distributed coordination requirements justify it.

# **21. Implement Redis Distributed Cache in ASP.NET Core**

## **Step 1 – Run Redis**

For local development, Redis can be run using Docker if a suitable Redis image is available in your environment.

Example:

```
docker run --name ecommerce-redis -p 6379:6379 -d redis
```

Verify:

```
docker ps
```

Redis is now available at:

```
localhost:6379
```

For production, use an appropriate Redis deployment, secured configuration, network restrictions, authentication, and persistence/availability settings as required.

## **Step 2 – Install Redis Cache Package**

In the ASP.NET Core project:

```
dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
```

## **Step 3 – Configure Redis**

`appsettings.json`

```
{
  "ConnectionStrings": {
    "Redis": "localhost:6379"
  }
}
```

For real production applications, connection credentials and secrets should be managed securely rather than committed into source control.

## **Step 4 – Register Redis**

```
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "ECommerce:";
});

builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();
```

The `InstanceName` helps prefix cache keys.

For example:

```
ECommerce:product:101
ECommerce:cart:user:1001
```

# **22. Using IDistributedCache**

ASP.NET Core provides the `IDistributedCache` abstraction. It allows the application to interact with distributed caching without directly depending on Redis-specific APIs.

```
Application
    |
    v
IDistributedCache
    |
    v
Redis Implementation
    |
    v
Redis Server
```

The application depends on an abstraction. Redis is the implementation. This gives us flexibility to change the backing cache technology if necessary.

## **23. Redis Product Cache – Complete Example**

### **Product Model**

```
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
}
```

### **Product Service**

```
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

public class ProductService
{
    private readonly IDistributedCache _cache;
    private readonly IProductRepository _repository;

    public ProductService(IDistributedCache cache,IProductRepository repository)
    {
        _cache = cache;
        _repository = repository;
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        string cacheKey = $"product:{id}";

        // 1. Try Redis Cache
        string? cachedData = await _cache.GetStringAsync(cacheKey);

        if (cachedData is not null)
        {
            Console.WriteLine("Redis Cache HIT");
            return JsonSerializer.Deserialize<Product>(cachedData);
        }

        Console.WriteLine("Redis Cache MISS");

        // 2. Query Database
        Product? product = await _repository.GetByIdAsync(id);

        if (product is null)
        {
            return null;
        }

        // 3. Serialize
        string json =JsonSerializer.Serialize(product);

        // 4. Store in Redis
        await _cache.SetStringAsync(cacheKey,json,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =TimeSpan.FromMinutes(5)
            });

        // 5. Return data
        return product;
    }
}
```

### **Cache-Aside Architecture**

```
             GetProduct(101)
                    |
                    v
             IDistributedCache
                    |
              +-----+-----+
              |           |
             HIT         MISS
              |           |
              v           v
          Deserialize  Repository
              |           |
              |           v
              |        Database
              |           |
              |           v
              |        Serialize
              |           |
              |           v
              |          Redis
              |           |
              +-----+-----+
                    |
                    v
              Return Product
```

# **24. Redis Cache Invalidation**

When the product changes, the cached value must be invalidated.

```
public async Task UpdateProductAsync(Product product)
{
    await _repository.UpdateAsync(product);
    string cacheKey = $"product:{product.Id}";
    await _cache.RemoveAsync(cacheKey);
}
```

The next read:

```
GET product:101
       |
       v
Redis Cache MISS
       |
       v
Database
       |
       v
Fresh Product
       |
       v
Redis Updated
```

This is an example of **write-through-to-database followed by cache invalidation**.

# **25. Shopping Cart – A Practical Redis Use Case**

Shopping carts are different from product catalogs.

The cart is:

- User-specific
- Frequently modified
- Temporary
- Accessed frequently
- Needed across application instances

Redis is a good candidate for storing cart data.

### **Cart model**

```
public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
```

### **Redis key**

```
cart:user:1001
```

### **Cart data**

```
[
  {
    "productId": 101,
    "productName": "Laptop",
    "price": 65000,
    "quantity": 1
  },
  {
    "productId": 102,
    "productName": "Mouse",
    "price": 800,
    "quantity": 2
  }
]
```

### **Cart lifecycle**

```
Customer Login
      |
      v
Load Cart from Redis
      |
      v
Add Product
      |
      v
Update Cart
      |
      v
Save to Redis
      |
      v
Customer Continues Shopping
      |
      v
Checkout
      |
      v
Create Order
      |
      v
Clear Cart
```

Unlike product catalog caching, shopping cart data is user-specific. The key must include a suitable user/session identifier.

# **26. Session Management**

Session is a way to associate data with a user's browsing session.

Examples:

- Shopping cart reference
- Temporary checkout information
- Selected currency
- Temporary navigation state

Session should not be used as a replacement for a permanent database. For example, a completed order must be stored in the business database.

## **ASP.NET Core Session Using Distributed Cache**

### **Step 1 – Register distributed cache**

For a development example:

```
builder.Services.AddDistributedMemoryCache();
```

For a scaled application, use Redis:

```
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});
```

### **Step 2 – Register session**

```
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
```

### **Step 3 – Middleware**

```
app.UseRouting();
app.UseSession();
app.MapControllers();
```

Session middleware must be configured in the appropriate position in the middleware pipeline.

# **27. Session-Based Shopping Cart Example**

```
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    [HttpPost("add")]
    public IActionResult AddItem(int productId, int quantity)
    {
        HttpContext.Session.SetInt32($"product:{productId}", quantity);
        return Ok(new   {Message = "Product added to session cart"});
    }

    [HttpGet]
    public IActionResult GetCart()
    {
        int? quantity =HttpContext.Session.GetInt32("product:101");
        return Ok(new {ProductId = 101,Quantity = quantity ?? 0 });
    }
}
```

This is a simplified teaching example. In a production cart, we would store a complete cart representation, use a proper cart service, and handle updates, concurrency, expiration, and checkout consistency.

### **Session Architecture**

```
Customer Browser
       |
       v
Session Cookie
       |
       v
ASP.NET Core API
       |
       v
Session Middleware
       |
       v
Distributed Session Store
       |
       v
      Redis
```

The browser normally carries the session identifier, while session data is stored on the server-side session store.

# **28. Redis vs In-Memory Cache vs Session**

| Feature               | IMemoryCache       | Redis                          | Session                              |
| --------------------- | ------------------ | ------------------------------ | ------------------------------------ |
| Storage               | Application memory | External data store            | Session store                        |
| Shared across servers | No                 | Yes                            | Yes, if distributed store configured |
| Application restart   | Cache lost         | Depends on Redis configuration | Depends on store                     |
| Use case              | Local data caching | Shared caching                 | User session data                    |
| Performance           | Very fast          | Very fast                      | Depends on backing store             |
| Scope                 | Application        | Distributed                    | User/session                         |
| Example               | Categories         | Product cache                  | Shopping cart/session                |

### **Selection rule**

- **IMemoryCache:** Fast local cache.
- **Redis:** Shared distributed cache.
- **Session:** Temporary user-specific session state.
- **Output Cache:** Cache generated HTTP responses.

These technologies may coexist in the same application.

# **29. Advanced Caching Patterns**

Now we move from basic caching to application performance engineering. A professional developer must understand the patterns behind caching.

## **Pattern 1 – Cache-Aside**

The application controls reading and writing.

```
Read
 |
 v
Cache
 |
 +--- HIT ---> Return
 |
 +--- MISS
       |
       v
    Database
       |
       v
     Cache
       |
       v
     Return
```

**Use case:** Product catalog, product details, categories. This is the pattern implemented in our earlier examples.

## **Pattern 2 – Read-Through Cache**

The cache abstraction or caching layer is responsible for retrieving missing data from the underlying data source.

```
Application
     |
     v
Cache Layer
     |
     +---- HIT ----> Return Data
     |
     +---- MISS
              |
              v
           Database
              |
              v
           Cache Data
              |
              v
           Return
```

The application interacts with the cache as the primary data retrieval interface. The cache layer performs the loading operation.

## **Pattern 3 – Write-Through Cache**

When the application writes data, it updates the primary data source and the cache as part of the same logical operation.

```
Update Product
      |
      v
Business Service
      |
      +------> Database
      |
      +------> Cache
```

The purpose is to keep the cache updated after writes. However, writing to two independent systems does not automatically provide atomicity. Failures can occur:

```
Database Update SUCCESS
Cache Update FAILURE
```

Therefore, write-through implementations need error handling, consistency decisions, and possibly retry or reconciliation mechanisms.

## **Pattern 4 – Write-Behind / Write-Back Cache**

The application first updates the cache. The cache or another mechanism later persists the data to the primary data store.

```
Customer Update
       |
       v
      Cache
       |
       v
     Return
       |
       v
Asynchronous Persistence
       |
       v
    Database
```

This can reduce write latency.

But it introduces risks:

- Data loss
- Persistence failures
- Ordering issues
- Duplicate updates
- Recovery complexity

For financial transactions, inventory reservations, and order creation, write-behind must be designed carefully. It is not a pattern to apply casually to critical business data.

## **Pattern 5 – Refresh-Ahead Cache**

Refresh data before it expires.

```
Cache Entry
     |
     v
Expiration Approaching
     |
     v
Background Refresh
     |
     v
Fresh Data Stored
```

The objective is to reduce cache misses and avoid users waiting for a database query.

Use cases:

- Popular products
- Frequently requested categories
- Frequently accessed configuration
- Dashboard data

# **30. Cache Stampede – A Real Production Problem**

Imagine a product is cached for 5 minutes. Thousands of customers are requesting it. At exactly 5 minutes, the cache entry expires. Now 1,000 requests arrive simultaneously. All 1,000 requests discover:

```
CACHE MISS
```

All 1,000 requests query the database.

```
                    Product Cache
                         |
                    Entry Expires
                         |
                 +-------+-------+
                 |       |       |
                 v       v       v
              Request Request Request
                 |       |       |
                 +-------+-------+
                         |
                         v
                      Database
```

The database receives a burst of identical queries. This is called a **Cache Stampede** or **Thundering Herd Problem**.

## **Solution 1 – Request Coalescing**

Allow only one request to retrieve the missing data. Other concurrent requests wait for the result.

```
Request 1 ----> Cache MISS ----> Database
Request 2 ----> Wait
Request 3 ----> Wait
Request 4 ----> Wait

Database Result
      |
      v
Populate Cache
      |
      v
Requests 2, 3, 4 receive result
```

## **Solution 2 – Locking**

A lock can be used to ensure that only one operation populates a cache entry at a time. Conceptually:

```
if (cacheMiss)
{
    await acquireLock();

    try
    {
        // Recheck cache after acquiring lock

        if (cacheMiss)
        {
            // Load from database
            // Populate cache
        }
    }
    finally
    {
        releaseLock();
    }
}
```

The second cache check is important because another request may have populated the cache while this request was waiting. For distributed systems, a lock must be designed carefully. A local lock only protects a single process.

## **Solution 3 – TTL Jitter**

Instead of every cache entry expiring at exactly five minutes, add a small randomized variation.

```
Product A: 5 min 12 sec
Product B: 4 min 48 sec
Product C: 5 min 31 sec
Product D: 4 min 55 sec
```

This spreads expiration times and can reduce simultaneous cache misses.

# **31. Cache Invalidation Strategies**

Cache invalidation can be performed in several ways.

| Strategy                 | Description                         |
| ------------------------ | ----------------------------------- |
| TTL expiration           | Entry expires after configured time |
| Explicit invalidation    | Remove entry after a write          |
| Event-based invalidation | A change event invalidates cache    |
| Versioned cache key      | New data uses a new key/version     |
| Refresh                  | Replace stale data proactively      |

### **Event-based invalidation example**

```
Product Updated
      |
      v
Product Service
      |
      v
ProductUpdated Event
      |
      v
Cache Invalidation Consumer
      |
      v
Redis Cache
      |
      v
Remove product:101
```

This can be useful when multiple services need to react to product changes. For example:

```
Product Service
     |
     v
ProductUpdated Event
     |
     +------> Search Index
     |
     +------> Product Cache
     |
     +------> Recommendation Cache
```

This introduces event-driven architecture into cache invalidation.

# **32. HybridCache – Combining Local and Distributed Caching**

Modern applications often benefit from a combination of:

- Local memory cache
- Distributed cache

Instead of manually managing two cache layers for every operation, a hybrid caching abstraction can provide a unified interface. In .NET, `HybridCache` is available in modern .NET versions and combines in-process caching with a secondary distributed cache when configured.

## **Architecture**

```
                 Application
                      |
                      v
                  HybridCache
                      |
               +------+------+
               |             |
               v             v
          Local Cache     Redis Cache
               |             |
               +------+------+
                      |
                      v
                   Database
```

### **First Request**

```
Application
    |
    v
Local Cache MISS
    |
    v
Redis MISS
    |
    v
Database
    |
    v
Redis Updated
    |
    v
Local Cache Updated
    |
    v
Return Data
```

### **Subsequent Request – Same Instance**

```
Application
    |
    v
Local Cache HIT
    |
    v
Return Data
```

### **Request – Another Application Instance**

```
API-2
  |
  v
Local Cache MISS
  |
  v
Redis HIT
  |
  v
Return Data
  |
  v
Populate Local Cache
```

The distributed cache acts as a shared layer, while the local cache can reduce network access for frequently accessed data.

## **33. HybridCache Example**

Register the service:

```
builder.Services.AddHybridCache();
```

Inject it:

```
using Microsoft.Extensions.Caching.Hybrid;

public class ProductService
{
    private readonly HybridCache _cache;
    private readonly IProductRepository _repository;

    public ProductService( HybridCache cache, IProductRepository repository)
    {
        _cache = cache;
        _repository = repository;
    }

    public async Task<Product?> GetProductByIdAsync(int id,CancellationToken cancellationToken = default)
    {
        return await _cache.GetOrCreateAsync($"product:{id}",
            async token => { return await _repository.GetByIdAsync(id,token);},
            cancellationToken: cancellationToken);
    }
}
```

This demonstrates the idea of a unified caching abstraction. The factory loads data when the cache does not have an applicable entry. In a production implementation, configure the cache expiration policies and the distributed secondary cache according to the application's needs and the installed framework/package version.

# **34. Advanced Cache Key Design**

A cache key is an identifier for the cached data. Poor cache key design can cause:

- Data collisions
- Incorrect responses
- Security problems
- Excessive cache entries
- Poor cache hit rates

### **Poor cache key**

```
product
```

This key does not identify which product.

### **Better cache key**

```
product:101
```

### **Category**

```
products:category:laptops
```

### **Search**

```
products:search:laptop:70000
```

### **User cart**

```
cart:user:1001
```

### **Tenant**

```
tenant:transflower:product:101
```

### **Versioned key**

```
product:v2:101
```

Versioning may help when the cached data structure changes.

## **Cache Key Design Principles**

1. Include the entity identifier.
2. Include dimensions that affect the result.
3. Avoid sensitive personal information in keys.
4. Use predictable naming conventions.
5. Include tenant or user boundaries when required.
6. Avoid uncontrolled cardinality.
7. Keep key formats consistent.

# **35. Caching and Security**

Caching can introduce serious security vulnerabilities if implemented incorrectly. Imagine an API:

```
GET /api/orders
```

Customer A requests the API.

Cache stores:

```
orders
```

Customer B requests the same endpoint. If the cache key does not distinguish users, Customer B might receive Customer A's orders.

### **Unsafe Design**

```
Cache Key:

orders
```

### **Safer Design**

```
orders:user:1001
orders:user:1002
```

However, user identity must be obtained from a trusted authenticated context. Never rely on a client-provided user ID alone to establish authorization.

### **Security considerations**

- Never cache confidential data in shared caches without proper isolation.
- Use authorization-aware cache design.
- Avoid caching authentication tokens or secrets as ordinary business data.
- Use HTTPS.
- Secure Redis network access.
- Configure authentication and access controls.
- Avoid exposing Redis directly to the public Internet.
- Handle cache serialization safely.
- Consider cache poisoning risks.
- Ensure correct cache partitioning for multi-tenant applications.

### **Mentor principle**

> A fast application that exposes another customer's data is not a successful application.

# **36. Caching and Performance Measurement**

How do we know caching improved the application?

We measure.

## **Before Caching**

| Metric                | Value  |
| --------------------- | ------ |
| Average response time | 300 ms |
| Database calls        | 1,000  |
| Cache hits            | 0      |
| Cache misses          | 0      |
| CPU utilization       | 70%    |
| Database load         | High   |

## **After Caching**

| Metric                | Value   |
| --------------------- | ------- |
| Average response time | 40 ms   |
| Database calls        | 150     |
| Cache hits            | 850     |
| Cache misses          | 150     |
| CPU utilization       | 35%     |
| Database load         | Reduced |

These numbers are illustrative. The actual improvement depends on the workload, architecture, data, infrastructure, and caching policy.

# **37. Important Performance Metrics**

| Metric               | Meaning                                        |
| -------------------- | ---------------------------------------------- |
| Response time        | Time taken to return a response                |
| Latency              | Delay experienced by a request                 |
| Throughput           | Requests processed per second                  |
| Cache hit ratio      | Percentage of cache requests served from cache |
| Cache miss ratio     | Percentage of requests requiring cache loading |
| Database query count | Number of database operations                  |
| CPU utilization      | CPU usage                                      |
| Memory utilization   | Memory consumption                             |
| Redis latency        | Cache access delay                             |
| Error rate           | Percentage of failed requests                  |

### **Cache Hit Ratio**

\\[ \text{Cache Hit Ratio} = \frac{\text{Cache Hits}}{\text{Total Cache Requests}} \times 100 \\]

Example:

```
Total Cache Requests = 1,000
Cache Hits = 850
Cache Misses = 150
```

\\[ \text{Hit Ratio} = \frac{850}{1000}\times100=85\\% \\]

An 85% hit ratio means 85% of cache requests were served from the cache. However, a high hit ratio alone does not guarantee a good application.

We must also measure:

- Data correctness
- Response latency
- Cache size
- Database load
- Stale-data behavior
- Error rates

# **38. Cache Penetration**

Cache penetration occurs when requests repeatedly query data that does not exist. Example:

```
GET /api/products/999999
```

Product 999999 does not exist. The cache does not contain the product. The database also does not contain the product. Repeated requests keep reaching the database.

```
Request
  |
  v
Cache MISS
  |
  v
Database
  |
  v
Not Found
```

Because no data was stored, the next request also results in a cache miss.

## **Solution: Negative Caching**

We can cache the fact that the requested item does not exist for a short duration. Conceptually:

```
product:999999
    |
    v
  NOT FOUND
    |
    v
Cache negative result briefly
```

Example:

```
// Conceptual example: use a suitable nullable or
// explicit result type for distinguishing a miss
// from a cached "not found" value.

if (product is null)
{
    // Cache the not-found result briefly,
    // where appropriate.
}
```

Negative caching must be implemented carefully.

Do not confuse:

- Cache miss
- Cached not-found
- Database failure

A database timeout must not be cached as "product does not exist."

# **39. Hot Keys**

A hot key is a cache entry accessed extremely frequently.

Example:

```
product:101
```

This may represent a popular laptop during a sale.

```
1,000,000 requests
       |
       v
product:101
       |
       v
 Redis
```

Hot keys can become a performance bottleneck.

Potential strategies:

- Local cache in front of Redis
- Replication/read distribution
- Cache refresh optimization
- Request coalescing
- Appropriate infrastructure scaling
- Avoid unnecessary serialization
- Optimize access patterns

# **40. Cache Memory Management**

Caching too much data can create memory pressure. Suppose our product catalog contains:

```
10,00,000 products
```

If every product is cached permanently, memory consumption may become excessive. We should use:

- Expiration
- Appropriate entry sizes
- Cache capacity policies
- Cache only frequently accessed data
- Avoid excessively large objects
- Avoid uncontrolled cache key generation

### **Cache should not become another database.**

Caching is an optimization layer. The database remains the durable source of truth for business data unless the architecture deliberately defines a different system of record.

# **41. E-Commerce Caching Architecture – Recommended Design**

Now let's combine everything into one architecture.
 

```
                      CUSTOMER
                         |
                         v
                     React UI
                         |
                         v
                   API Gateway
                         |
           +-------------+-------------+
           |             |             |
           v             v             v
      Products API   Orders API    Cart API
           |             |             |
           v             v             v
      Output Cache   Output Cache   Session/Cart
           |             |             |
           v             v             v
       Service Layer Service Layer  Cart Service
           |             |             |
           +-------------+-------------+
                         |
                         v
                  Hybrid / Redis
                         |
                         v
                     Database
```

## **42. Cache Selection for Our E-Commerce Application**

### **Product Catalog**

```
GET /api/products
```

**Recommended:** Output Cache + data cache depending on query and service architecture.

Reason:

- Frequently requested
- Read-heavy
- Changes less frequently than it is read

### **Product Details**

```
GET /api/products/101
```

**Recommended:** Data cache / HybridCache.

Reason:

- Frequently accessed product
- Reusable business data
- Cache invalidation after product update

### **Shopping Cart**

```
GET /api/cart
```

**Recommended:** Redis-backed distributed storage where sharing across instances is required.

Reason:

- User-specific
- Frequently updated
- Must survive requests routed to different servers

### **Inventory**

```
GET /api/inventory/101
```

**Recommended:** Carefully selected short TTL or no cache depending on business correctness requirements.

Reason:

- Inventory changes frequently
- Stale inventory may cause overselling

### **Order Details**

```
GET /api/orders/1001
```

**Recommended:** Short cache lifetime, carefully partitioned by authorization, or no cache where freshness is critical.

Reason:

- Status changes during processing
- User-specific data
- Correctness and security are important

### **Product Categories**

```
GET /api/categories
```

**Recommended:** Longer TTL.

Reason:

- Categories change infrequently
- Read-heavy data

# **43. TAP Hands-On Lab – Application Performance**

## **Lab Title**

**Implement Caching in an ASP.NET Core E-Commerce Application**

### **Objective**

Students will implement and compare:

1. Output caching
2. In-memory caching
3. Redis distributed caching
4. Session management
5. Cache invalidation
6. Performance measurement

## **Lab 1 – Baseline Performance**

Create the Products API.

```
GET /api/products
```

Initially, do not implement caching.

Measure:

- Response time
- Database query count
- Concurrent requests
- CPU utilization

Record results.

## **Lab 2 – Implement Output Cache**

Implement:

```
[OutputCache(Duration = 60)]
```

Test repeated requests.

Observe:

- First request
- Subsequent requests
- Response time
- Database query count

## **Lab 3 – Implement IMemoryCache**

Implement:

```
GetProductById()
```

Use the cache-aside pattern.

Observe:

```
First Request  = Cache MISS
Second Request = Cache HIT
```

## **Lab 4 – Implement Redis**

Configure Redis.

Implement:

```
Product Service
      |
      v
IDistributedCache
      |
      v
Redis
      |
      v
Database
```

Compare memory caching with Redis caching.

## **Lab 5 – Cache Invalidation**

Update a product price.

```
Product Price Update
       |
       v
Database Update
       |
       v
Remove Cache
       |
       v
Fresh Data on Next Request
```

Verify that the next request returns the updated price.

## **Lab 6 – Shopping Cart**

Implement:

```
Add Product
Update Quantity
Remove Product
View Cart
Checkout
```

Store the cart using Redis.

Key:

```
cart:user:{userId}
```

Test:

- Multiple users
- Different carts
- Cart persistence across API instances
- Cart expiration

## **Lab 7 – Performance Testing**

Compare these scenarios:

| Scenario | Cache        | Response Time | DB Calls |
| -------- | ------------ | ------------- | -------- |
| A        | No cache     | Measure       | Measure  |
| B        | Output Cache | Measure       | Measure  |
| C        | IMemoryCache | Measure       | Measure  |
| D        | Redis        | Measure       | Measure  |
| E        | HybridCache  | Measure       | Measure  |

Students should not invent results.

They must run the tests and record actual observations.

# **44. Student Challenge – Performance Engineering**

## **Problem Statement**

Our E-Commerce application is experiencing high database load during product sales. The Products API is repeatedly executing expensive database queries for identical requests. Your task is to redesign the application using caching.

### **Requirements**

- Implement output caching for product catalog.
- Implement data caching for product details.
- Implement Redis distributed caching.
- Implement cache-aside.
- Implement cache expiration.
- Implement cache invalidation.
- Implement Redis-based shopping cart.
- Demonstrate cache hit and cache miss.
- Measure performance before and after caching.
- Explain stale data scenarios.
- Explain cache stampede.
- Explain why inventory should not be cached carelessly.
- Explain why user-specific data requires cache partitioning.
- Deploy two API instances and demonstrate shared cache.

# **45. Assessment Rubric**

| Assessment                            | Weight   |
| ------------------------------------- | -------- |
| Understanding performance bottlenecks | 10%      |
| Output caching                        | 15%      |
| In-memory caching                     | 10%      |
| Redis implementation                  | 20%      |
| Cache invalidation                    | 10%      |
| Shopping cart/session design          | 10%      |
| Performance measurement               | 10%      |
| Security and correctness              | 10%      |
| Technical explanation                 | 5%       |
| **Total**                             | **100%** |

The student should demonstrate the application and explain the request flow.

Code generation alone is not sufficient.

# **46. Performance Engineering Mindset**

A junior developer asks:

> How do I implement Redis?

A software engineer asks:

> Why is this application slow?

An experienced engineer asks:

> Which component is the bottleneck? What is the workload? Is the data read-heavy or write-heavy? What is the freshness requirement? Will caching introduce consistency or security problems?

That is the transition we want our TAP students to make.

# **47. Application Performance Optimization Roadmap**

```
Understand the Problem
        |
        v
Measure Response Time
        |
        v
Identify Bottleneck
        |
        v
Optimize Database Queries
        |
        v
Add Output Caching
        |
        v
Add Data Caching
        |
        v
Introduce Redis
        |
        v
Scale Application
        |
        v
Monitor Cache Behavior
        |
        v
Improve Architecture
```

Caching is one technique.

Other performance engineering techniques include:

- Database indexing
- Query optimization
- Pagination
- Asynchronous programming
- Connection pooling
- Compression
- CDN
- Load balancing
- Horizontal scaling
- Background processing
- Rate limiting
- Efficient serialization
- Profiling
- Observability

# **48. Mentor's Closing Story**

Imagine our E-Commerce application is a shop. Every customer asks the shopkeeper:

> Where is the laptop?

The shopkeeper walks into the warehouse, searches the inventory, returns, and answers. Now 1,000 customers ask the same question. The shopkeeper cannot serve everyone efficiently. We create a frequently accessed product display near the counter. Customers can quickly see popular products. That display is our cache. But the display is not the warehouse. When a product's price changes, the display must be updated. When stock is limited, the display must not mislead customers. When the shop grows into multiple branches, all branches may need access to a shared information system. That is where distributed caching becomes useful.

**Caching is not merely storing data in memory. It is designing an intelligent strategy for performance, freshness, consistency, security, and scalability.**

## **One-Page Summary for TAP Students**

## **Application Performance Through Caching**

E-Commerce Example

**Output Cache**

Cache complete HTTP responses.

`GET /api/products`

**IMemoryCache**

Cache application data within one application instance.

`product:101`

**Distributed Cache**

Share cached data across multiple application instances.

`API-1 + API-2 + API-3 → Redis`

**Redis**

Low-latency shared cache for catalog data, carts, and temporary application data.

`cart:user:1001`

**Session**

Store temporary user-specific session information.

`Session → Distributed Store`

**Advanced**

Cache-aside, read-through, write-through, write-behind, refresh-ahead, invalidation, stampede protection, negative caching, hot-key optimization, and HybridCache.

### **Transflower learning principle**

> **First understand the problem. Then measure. Then choose the optimization. Then implement. Then verify the improvement.**

A high-performance application is not built by adding Redis everywhere. It is built by making informed engineering decisions.