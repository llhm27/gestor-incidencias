package com.ucenm.gestorincidencias.ui

import android.content.Intent
import android.os.Bundle
import android.view.Menu
import android.view.MenuItem
import android.view.View
import android.widget.Toast
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import androidx.recyclerview.widget.LinearLayoutManager
import com.google.android.material.dialog.MaterialAlertDialogBuilder
import com.google.android.material.snackbar.Snackbar
import com.ucenm.gestorincidencias.R
import com.ucenm.gestorincidencias.data.ApiResultado
import com.ucenm.gestorincidencias.data.ApiService
import com.ucenm.gestorincidencias.data.CambiarEstadoRequest
import com.ucenm.gestorincidencias.data.Estados
import com.ucenm.gestorincidencias.data.Incidencia
import com.ucenm.gestorincidencias.data.RetrofitClient
import com.ucenm.gestorincidencias.data.SessionManager
import com.ucenm.gestorincidencias.data.llamarApi
import com.ucenm.gestorincidencias.databinding.ActivityIncidenciasBinding
import kotlinx.coroutines.launch

/**
 * Listado de incidencias (GET /api/incidencias) con resumen de estadísticas,
 * acciones de cambiar estado (PATCH) y eliminar con confirmación (DELETE).
 */
class IncidenciasActivity : AppCompatActivity() {

    private lateinit var binding: ActivityIncidenciasBinding
    private lateinit var session: SessionManager
    private lateinit var api: ApiService
    private lateinit var adapter: IncidenciaAdapter

    // Al volver del formulario con cambios, se recarga la lista.
    private val abrirFormulario = registerForActivityResult(ActivityResultContracts.StartActivityForResult()) { resultado ->
        if (resultado.resultCode == RESULT_OK) {
            cargar(mostrarPantallaCarga = false)
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        session = SessionManager(this)

        // Si el token ya venció, vuelve al login antes de llamar a la API.
        if (!session.haySesionValida()) {
            volverAlLoginPorSesion()
            return
        }

        binding = ActivityIncidenciasBinding.inflate(layoutInflater)
        setContentView(binding.root)
        title = getString(R.string.titulo_listado)
        supportActionBar?.subtitle = session.usuario

        api = RetrofitClient.obtener(session)

        adapter = IncidenciaAdapter(
            alTocar = { abrirEdicion(it) },
            alCambiarEstado = { cambiarEstado(it) },
            alEliminar = { confirmarEliminar(it) }
        )
        binding.recyclerIncidencias.layoutManager = LinearLayoutManager(this)
        binding.recyclerIncidencias.adapter = adapter

        binding.swipeRefresh.setOnRefreshListener { cargar(mostrarPantallaCarga = false) }
        binding.botonReintentar.setOnClickListener { cargar() }
        binding.botonNueva.setOnClickListener {
            abrirFormulario.launch(Intent(this, FormIncidenciaActivity::class.java))
        }

        cargar()
    }

    override fun onCreateOptionsMenu(menu: Menu): Boolean {
        menuInflater.inflate(R.menu.menu_incidencias, menu)
        return true
    }

    override fun onOptionsItemSelected(item: MenuItem): Boolean {
        if (item.itemId == R.id.accion_cerrar_sesion) {
            session.cerrarSesion()
            startActivity(Intent(this, LoginActivity::class.java))
            finish()
            return true
        }
        return super.onOptionsItemSelected(item)
    }

    private fun cargar(mostrarPantallaCarga: Boolean = true) {
        if (!session.haySesionValida()) {
            volverAlLoginPorSesion()
            return
        }

        binding.panelMensaje.visibility = View.GONE
        if (mostrarPantallaCarga) {
            binding.panelCargando.visibility = View.VISIBLE
        }

        lifecycleScope.launch {
            val resultado = llamarApi { api.listar() }
            binding.panelCargando.visibility = View.GONE
            binding.swipeRefresh.isRefreshing = false

            when (resultado) {
                is ApiResultado.Exito -> {
                    adapter.actualizar(resultado.datos)
                    actualizarEstadisticas(resultado.datos)
                    if (resultado.datos.isEmpty()) {
                        mostrarPanelMensaje(getString(R.string.lista_vacia), conReintentar = false)
                    }
                }
                is ApiResultado.SesionInvalida -> volverAlLoginPorSesion(resultado.mensaje)
                is ApiResultado.SinConexion -> {
                    adapter.actualizar(emptyList())
                    actualizarEstadisticas(emptyList())
                    mostrarPanelMensaje(resultado.mensaje, conReintentar = true)
                }
                is ApiResultado.Validacion -> mostrarPanelMensaje(resultado.mensaje, conReintentar = true)
                is ApiResultado.Error -> mostrarPanelMensaje(resultado.mensaje, conReintentar = true)
            }
        }
    }

    private fun actualizarEstadisticas(lista: List<Incidencia>) {
        val total = lista.size
        val abiertas = lista.count { !it.estaResuelta }
        val resueltas = lista.count { it.estaResuelta }

        binding.textoTotal.text = getString(R.string.total_incidencias, total)
        binding.textoAbiertas.text = getString(R.string.abiertas_incidencias, abiertas)
        binding.textoResueltas.text = getString(R.string.resueltas_incidencias, resueltas)
    }

    private fun abrirEdicion(incidencia: Incidencia) {
        val intent = Intent(this, FormIncidenciaActivity::class.java).apply {
            putExtra(FormIncidenciaActivity.EXTRA_ID, incidencia.id)
            putExtra(FormIncidenciaActivity.EXTRA_TITULO, incidencia.titulo)
            putExtra(FormIncidenciaActivity.EXTRA_DESCRIPCION, incidencia.descripcion)
            putExtra(FormIncidenciaActivity.EXTRA_ESTADO, incidencia.estado)
        }
        abrirFormulario.launch(intent)
    }

    private fun cambiarEstado(incidencia: Incidencia) {
        val nuevoEstado = if (incidencia.estaResuelta) Estados.ABIERTA else Estados.RESUELTA
        val aviso = Snackbar.make(binding.root, R.string.procesando, Snackbar.LENGTH_INDEFINITE)
        aviso.show()

        lifecycleScope.launch {
            val resultado = llamarApi { api.cambiarEstado(incidencia.id, CambiarEstadoRequest(nuevoEstado)) }
            aviso.dismiss()
            when (resultado) {
                is ApiResultado.Exito -> {
                    Toast.makeText(this@IncidenciasActivity, getString(R.string.estado_cambiado, nuevoEstado), Toast.LENGTH_SHORT).show()
                    cargar(mostrarPantallaCarga = false)
                }
                is ApiResultado.SesionInvalida -> volverAlLoginPorSesion(resultado.mensaje)
                is ApiResultado.SinConexion -> mostrarError(resultado.mensaje)
                is ApiResultado.Validacion -> mostrarError(resultado.mensaje)
                is ApiResultado.Error -> {
                    mostrarError(resultado.mensaje)
                    cargar(mostrarPantallaCarga = false)
                }
            }
        }
    }

    private fun confirmarEliminar(incidencia: Incidencia) {
        MaterialAlertDialogBuilder(this)
            .setTitle(R.string.confirmar_eliminar_titulo)
            .setMessage(getString(R.string.confirmar_eliminar_mensaje, incidencia.titulo))
            .setNegativeButton(R.string.cancelar, null)
            .setPositiveButton(R.string.eliminar) { _, _ -> eliminar(incidencia) }
            .show()
    }

    private fun eliminar(incidencia: Incidencia) {
        val aviso = Snackbar.make(binding.root, R.string.procesando, Snackbar.LENGTH_INDEFINITE)
        aviso.show()

        lifecycleScope.launch {
            val resultado = llamarApi { api.eliminar(incidencia.id) }
            aviso.dismiss()
            when (resultado) {
                is ApiResultado.Exito -> {
                    Toast.makeText(this@IncidenciasActivity, R.string.incidencia_eliminada, Toast.LENGTH_SHORT).show()
                    cargar(mostrarPantallaCarga = false)
                }
                is ApiResultado.SesionInvalida -> volverAlLoginPorSesion(resultado.mensaje)
                is ApiResultado.SinConexion -> mostrarError(resultado.mensaje)
                is ApiResultado.Validacion -> mostrarError(resultado.mensaje)
                is ApiResultado.Error -> {
                    mostrarError(resultado.mensaje)
                    cargar(mostrarPantallaCarga = false)
                }
            }
        }
    }

    private fun mostrarPanelMensaje(mensaje: String, conReintentar: Boolean) {
        binding.textoMensaje.text = mensaje
        binding.botonReintentar.visibility = if (conReintentar) View.VISIBLE else View.GONE
        binding.panelMensaje.visibility = View.VISIBLE
    }

    private fun mostrarError(mensaje: String) {
        Snackbar.make(binding.root, mensaje, Snackbar.LENGTH_LONG).show()
    }
}
