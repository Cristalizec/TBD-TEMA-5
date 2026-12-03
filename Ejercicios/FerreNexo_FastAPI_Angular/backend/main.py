from contextlib import asynccontextmanager, contextmanager
from pathlib import Path
import json
import sqlite3
from fastapi import FastAPI, HTTPException, status
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel, Field, ConfigDict
ROOT = Path(__file__).resolve().parent
DB = ROOT / 'ferre_nexo.db'
class ProductoIn(BaseModel):
    model_config = ConfigDict(str_strip_whitespace=True, extra='forbid')
    sku: str = Field(min_length=1, max_length=40)
    nombre: str = Field(min_length=1, max_length=120)
    categoria: str = Field(min_length=1, max_length=60)
    precio: float = Field(ge=0, le=1000000, allow_inf_nan=False)
    stock: int = Field(ge=0, le=1000000)
class Producto(ProductoIn):
    id: int
@contextmanager
def db():
    con = sqlite3.connect(DB, timeout=10)
    con.row_factory = sqlite3.Row
    try:
        with con:
            yield con
    finally:
        con.close()
@asynccontextmanager
async def lifespan(app):
    with db() as con:
        con.executescript((ROOT/'schema.sql').read_text(encoding='utf-8'))
        if not con.execute("SELECT 1 FROM app_meta WHERE clave='seed_v1'").fetchone():
            items=json.loads((ROOT/'seed.json').read_text(encoding='utf-8'))
            con.executemany('INSERT OR IGNORE INTO productos(sku,nombre,categoria,precio,stock) VALUES (:sku,:nombre,:categoria,:precio,:stock)',items)
            con.execute("INSERT INTO app_meta VALUES ('seed_v1','1')")
    yield

app=FastAPI(title='FerreNexo API',version='1.0.0',lifespan=lifespan)
app.add_middleware(CORSMiddleware,allow_origins=['http://localhost:4200','http://127.0.0.1:4200'],allow_methods=['GET','POST','PUT','DELETE'],allow_headers=['*'])

@app.get('/health')
def health():
    with db() as con: con.execute('SELECT 1').fetchone()
    return {'status':'ok','database':'SQLite'}

@app.get('/api/productos',response_model=list[Producto])
def listar():
    with db() as con: return [dict(row) for row in con.execute('SELECT * FROM productos ORDER BY id')]

@app.get('/api/productos/{id}',response_model=Producto)
def consultar(id:int):
    with db() as con: row=con.execute('SELECT * FROM productos WHERE id=?',(id,)).fetchone()
    if row is None: raise HTTPException(404,'Producto no encontrado')
    return dict(row)

@app.post('/api/productos',response_model=Producto,status_code=201)
def crear(producto:ProductoIn):
    try:
        with db() as con:
            cur=con.execute('INSERT INTO productos(sku,nombre,categoria,precio,stock) VALUES (:sku,:nombre,:categoria,:precio,:stock)',producto.model_dump())
            id=cur.lastrowid
    except sqlite3.IntegrityError: raise HTTPException(409,'SKU duplicado o datos invalidos')
    return consultar(id)

@app.put('/api/productos/{id}',response_model=Producto)
def actualizar(id:int,producto:ProductoIn):
    try:
        with db() as con:
            cur=con.execute('UPDATE productos SET sku=:sku,nombre=:nombre,categoria=:categoria,precio=:precio,stock=:stock WHERE id=:id',dict(producto.model_dump(),id=id))
            if cur.rowcount==0: raise HTTPException(404,'Producto no encontrado')
    except sqlite3.IntegrityError: raise HTTPException(409,'SKU duplicado o datos invalidos')
    return consultar(id)

@app.delete('/api/productos/{id}',status_code=204)
def eliminar(id:int):
    with db() as con:
        if con.execute('DELETE FROM productos WHERE id=?',(id,)).rowcount==0: raise HTTPException(404,'Producto no encontrado')
