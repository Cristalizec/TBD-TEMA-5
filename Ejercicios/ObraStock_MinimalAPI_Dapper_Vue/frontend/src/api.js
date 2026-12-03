async function request(path,options={}){
 const r=await fetch(`/api/productos${path}`,{...options,headers:{'Content-Type':'application/json',...options.headers}});
 if(!r.ok){let data;try{data=await r.json()}catch{} throw new Error(data?.detail||`Error HTTP ${r.status}`);}
 return r.status===204?null:r.json();
}
export const api={listar:()=>request(''),guardar:(p,id)=>request(id==null?'':`/${id}`,{method:id==null?'POST':'PUT',body:JSON.stringify(p)}),eliminar:id=>request(`/${id}`,{method:'DELETE'})};
