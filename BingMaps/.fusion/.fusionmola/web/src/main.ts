const query=document.querySelector<HTMLInputElement>('#query')!;
const agent=document.querySelector<HTMLSelectElement>('#agent')!;
const out=document.querySelector<HTMLElement>('#out')!;
document.querySelector<HTMLButtonElement>('#go')!.onclick=async()=>{
 out.textContent='Working...';
 try {const response=await fetch('http://localhost:5000/v1/agents/'+encodeURIComponent(agent.value)+'/run',{
  method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({query:query.value,correlationId:crypto.randomUUID(),tenantId:'demo-only',purpose:'research'})
 });const data:unknown=await response.json();out.textContent=JSON.stringify(data,null,2);}
 catch(e){out.textContent='Start the .NET API at http://localhost:5000: '+String(e)}
};
