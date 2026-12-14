document.getElementById("abrir-menu")?.addEventListener("click", () => {
  document.body.classList.toggle("nav-abierta");
});

function rotularTablas(zona) {
  for (const tabla of zona.querySelectorAll(".tabla-contenedor table")) {
    const titulos = Array.from(tabla.querySelectorAll("thead th"), th => th.textContent.trim());
    if (!titulos.length) continue;
    for (const celda of tabla.querySelectorAll("tbody td")) {
      if (celda.colSpan === 1) celda.dataset.titulo = titulos[celda.cellIndex];
    }
    tabla.classList.add("tabla-adaptable");
  }
}
rotularTablas(document);

document.addEventListener("submit", (evento) => {
  const form = evento.target;
  if (!(form instanceof HTMLFormElement)) return;
  if (!form.dataset.ajaxLista) return;
  const cursos = form.querySelector("[name=paginaCursos]");
  const carreras = form.querySelector("[name=paginaCarreras]");
  if (cursos) cursos.value = "1";
  if (carreras) carreras.value = "1";
  const boton = form.querySelector("[type=submit]");
  if (boton) boton.disabled = true;
});

document.addEventListener("change", (evento) => {
  const destino = evento.target instanceof Element ? evento.target : null;
  const form = destino?.closest("form[data-ajax-lista]");
  if (!form || !destino.matches("select") || !form.dataset.ajaxLista) return;
  const cursos = form.querySelector("[name=paginaCursos]");
  if (cursos) cursos.value = "1";
  actualizarLista(form);
});

document.addEventListener("click", (evento) => {
  const destino = evento.target instanceof Element ? evento.target : null;
  const enlace = destino?.closest("#lista-cursos a[data-pagina]");
  if (!enlace) return;
  const form = document.querySelector("form[data-ajax-lista]");
  if (!form || !form.dataset.ajaxLista) return;
  evento.preventDefault();
  const cursos = form.querySelector("[name=paginaCursos]");
  if (cursos) cursos.value = enlace.dataset.pagina || "1";
  actualizarLista(form);
});

let listaActiva = null;

async function actualizarLista(form) {
  if (listaActiva) listaActiva.abort();
  const control = new AbortController();
  listaActiva = control;
  const boton = form.querySelector("[type=submit]");
  if (boton) boton.disabled = true;
  const params = new URLSearchParams(new FormData(form));
  const zona = document.getElementById("lista-cursos");
  try {
    const respuesta = await fetch(`${form.dataset.ajaxLista}?${params.toString()}`, {
      headers: { "X-Requested-With": "XMLHttpRequest" },
      signal: control.signal
    });
    if (!respuesta.ok) throw new Error("estado");
    const html = await respuesta.text();
    if (listaActiva !== control || !zona) return;
    zona.innerHTML = html;
    rotularTablas(zona);
    const aviso = document.getElementById("aviso-lista");
    if (aviso) aviso.hidden = true;
  } catch (error) {
    if (error.name === "AbortError") return;
    const aviso = document.getElementById("aviso-lista");
    if (aviso) aviso.hidden = false;
  } finally {
    if (listaActiva === control && boton) boton.disabled = false;
  }
}
