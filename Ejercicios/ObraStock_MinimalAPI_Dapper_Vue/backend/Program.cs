using Dapper;
using Microsoft.Data.Sqlite;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173").AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
app.MapOpenApi();
var root = app.Environment.ContentRootPath;
var connectionString = new SqliteConnectionStringBuilder { DataSource = Path.Combine(root, "obrastock.db"), DefaultTimeout = 10 }.ToString();
SqliteConnection Open() { var c = new SqliteConnection(connectionString); c.Open(); return c; }
using (var db = Open()) {
    db.Execute(File.ReadAllText(Path.Combine(root, "schema.sql")));
    using var tx = db.BeginTransaction();
    if (db.ExecuteScalar<long>("SELECT COUNT(*) FROM app_meta WHERE clave='seed_v1'", transaction: tx) == 0) {
        var seed = JsonSerializer.Deserialize<List<ProductoInput>>(File.ReadAllText(Path.Combine(root, "seed.json")), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        db.Execute("INSERT OR IGNORE INTO productos(sku,nombre,categoria,precio,stock) VALUES (@Sku,@Nombre,@Categoria,@Precio,@Stock)", seed, tx);
        db.Execute("INSERT INTO app_meta VALUES ('seed_v1','1')", transaction: tx);
    }
    tx.Commit();
}
app.MapGet("/", () => Results.Redirect("/openapi/v1.json"));
app.MapGet("/health", () => { using var db=Open(); db.ExecuteScalar<long>("SELECT 1"); return Results.Ok(new {status="ok",database="SQLite"}); });
var api=app.MapGroup("/api/productos");
api.MapGet("", () => {using var db=Open();return Results.Ok(db.Query<Producto>("SELECT * FROM productos ORDER BY id").ToList());});
api.MapGet("/{id:int}", (int id) => {
    using var db=Open(); var p=db.QuerySingleOrDefault<Producto>("SELECT * FROM productos WHERE id=@Id",new {Id=id});
    return p is null ? Results.NotFound(new {detail="Producto no encontrado"}) : Results.Ok(p);
});
api.MapPost("", (ProductoInput input) => {
    var (p,error)=Validar(input); if(error is not null)return Results.BadRequest(new {detail=error});
    try { using var db=Open(); using var tx=db.BeginTransaction();
        db.Execute("INSERT INTO productos(sku,nombre,categoria,precio,stock) VALUES (@Sku,@Nombre,@Categoria,@Precio,@Stock)",p,tx);
        var id=db.ExecuteScalar<long>("SELECT last_insert_rowid()",transaction:tx);
        var result=db.QuerySingle<Producto>("SELECT * FROM productos WHERE id=@Id",new {Id=id},tx);tx.Commit();
        return Results.Created($"/api/productos/{id}",result);
    } catch(SqliteException ex) when(ex.SqliteErrorCode==19){return Results.Conflict(new {detail="SKU duplicado o datos invalidos"});}
});
api.MapPut("/{id:int}", (int id,ProductoInput input) => {
    var (p,error)=Validar(input);if(error is not null)return Results.BadRequest(new {detail=error});
    try {using var db=Open();using var tx=db.BeginTransaction();
        var args=new {Id=id,p!.Sku,p.Nombre,p.Categoria,p.Precio,p.Stock};
        if(db.Execute("UPDATE productos SET sku=@Sku,nombre=@Nombre,categoria=@Categoria,precio=@Precio,stock=@Stock WHERE id=@Id",args,tx)==0)return Results.NotFound(new {detail="Producto no encontrado"});
        var result=db.QuerySingle<Producto>("SELECT * FROM productos WHERE id=@Id",new {Id=id},tx);tx.Commit();return Results.Ok(result);
    }catch(SqliteException ex) when(ex.SqliteErrorCode==19){return Results.Conflict(new {detail="SKU duplicado o datos invalidos"});}
});
api.MapDelete("/{id:int}", (int id)=>{using var db=Open();return db.Execute("DELETE FROM productos WHERE id=@Id",new {Id=id})==0?Results.NotFound(new {detail="Producto no encontrado"}):Results.NoContent();});
app.Run();

static (ProductoInput?,string?) Validar(ProductoInput x){
    var sku=x.Sku?.Trim();var nombre=x.Nombre?.Trim();var categoria=x.Categoria?.Trim();
    if(string.IsNullOrEmpty(sku)||sku.Length>40||string.IsNullOrEmpty(nombre)||nombre.Length>120||string.IsNullOrEmpty(categoria)||categoria.Length>60)return (null,"Completa SKU, nombre y categoria con longitudes validas.");
    if(x.Precio is null || !double.IsFinite(x.Precio.Value)||x.Precio<0||x.Precio>1000000||x.Stock is null||x.Stock<0||x.Stock>1000000)return (null,"Precio y existencias deben ser valores validos entre 0 y 1000000.");
    return (new ProductoInput(sku,nombre,categoria,x.Precio,x.Stock),null);
}
public record ProductoInput(string? Sku,string? Nombre,string? Categoria,double? Precio,int? Stock);
public class Producto {public int Id {get;set;} public string Sku {get;set;}="";public string Nombre {get;set;}="";public string Categoria {get;set;}="";public double Precio {get;set;} public int Stock {get;set;} }
