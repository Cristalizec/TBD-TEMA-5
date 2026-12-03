import { Component, Injectable, inject, provideZonelessChangeDetection, signal, computed } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';
import { HttpClient, provideHttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
interface Datos { sku:string; nombre:string; categoria:string; precio:number; stock:number }
interface Producto extends Datos {id:number}
const vacio=():Datos=>({sku:'',nombre:'',categoria:'',precio:0,stock:0});
@Injectable({providedIn:'root'})
class InventarioApi {
  private http=inject(HttpClient); private url='/api/productos';
  listar(){return firstValueFrom(this.http.get<Producto[]>(this.url));}
  guardar(d:Datos,id:number|null){return firstValueFrom(id===null?this.http.post<Producto>(this.url,d):this.http.put<Producto>(`${this.url}/${id}`,d));}
  eliminar(id:number){return firstValueFrom(this.http.delete<void>(`${this.url}/${id}`));}
}
@Component({selector:'app-root',imports:[FormsModule],templateUrl:'./app.html'})
class App {
  private api=inject(InventarioApi);
  productos=signal<Producto[]>([]); busqueda=signal(''); categoria=signal(''); filtroStock=signal('todos');
  categorias=computed(()=>[...new Set(this.productos().map(p=>p.categoria))].sort());
  filtrados=computed(()=>this.productos().filter(p=>`${p.sku} ${p.nombre}`.toLowerCase().includes(this.busqueda().toLowerCase()) && (!this.categoria()||p.categoria===this.categoria()) && (this.filtroStock()==='todos'||(this.filtroStock()==='bajo'?p.stock>0&&p.stock<=10:p.stock===0))));
  unidades=computed(()=>this.productos().reduce((s,p)=>s+p.stock,0));
  valor=computed(()=>this.productos().reduce((s,p)=>s+p.stock*p.precio,0));
  alerta=computed(()=>this.productos().filter(p=>p.stock<=10).length);
  cargando=signal(false); ocupado=signal(false); conectado=signal(false); mensaje=signal(''); error=signal(''); abierto=signal(false); editId:number|null=null; form:Datos=vacio();
  constructor(){void this.cargar();}
  dinero(n:number){return new Intl.NumberFormat('es-MX',{style:'currency',currency:'MXN'}).format(n);}
  estado(p:Producto){return p.stock===0?'Agotado':p.stock<=10?'Stock bajo':'Disponible';}
  async cargar(){this.cargando.set(true);this.error.set('');try{this.productos.set(await this.api.listar());this.conectado.set(true);}catch{this.conectado.set(false);this.error.set('No se pudo consultar la API. Comprueba que FastAPI esté en ejecución.');}finally{this.cargando.set(false);}}
  abrir(p?:Producto){this.editId=p?.id??null;this.form=p?{sku:p.sku,nombre:p.nombre,categoria:p.categoria,precio:p.precio,stock:p.stock}:vacio();this.error.set('');this.abierto.set(true);}
  cerrar(){if(!this.ocupado())this.abierto.set(false);}
  async guardar(){if(this.ocupado())return;this.ocupado.set(true);this.error.set('');try{await this.api.guardar({...this.form},this.editId);this.abierto.set(false);this.mensaje.set('Producto guardado correctamente.');await this.cargar();}catch(e:any){this.error.set(typeof e?.error?.detail==='string'?e.error.detail:'Revisa los campos y la conexión con la API.');}finally{this.ocupado.set(false);}}
  async borrar(p:Producto){if(this.ocupado()||!confirm(`¿Eliminar ${p.nombre}?`))return;this.ocupado.set(true);this.error.set('');try{await this.api.eliminar(p.id);this.mensaje.set('Producto eliminado.');await this.cargar();}catch{this.error.set('No se pudo eliminar el producto.');}finally{this.ocupado.set(false);}}
}
bootstrapApplication(App,{providers:[provideHttpClient(),provideZonelessChangeDetection()]}).catch(console.error);
