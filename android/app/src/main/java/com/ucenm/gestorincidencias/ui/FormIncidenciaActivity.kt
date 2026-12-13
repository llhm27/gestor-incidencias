package com.ucenm.gestorincidencias.ui

import android.os.Bundle
import android.view.MenuItem
import android.view.View
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import com.ucenm.gestorincidencias.R
import com.ucenm.gestorincidencias.data.ActualizarIncidenciaRequest
import com.ucenm.gestorincidencias.data.ApiResultado
import com.ucenm.gestorincidencias.data.ApiService
import com.ucenm.gestorincidencias.data.CrearIncidenciaRequest
import com.ucenm.gestorincidencias.data.Estados
import com.ucenm.gestorincidencias.data.Incidencia
import com.ucenm.gestorincidencias.data.RetrofitClient
import com.ucenm.gestorincidencias.data.SessionManager
import com.ucenm.gestorincidencias.data.llamarApi
import com.ucenm.gestorincidencias.databinding.ActivityFormIncidenciaBinding
import kotlinx.coroutines.launch

/**
 * Formulario para crear (POST) o editar (PUT) una incidencia.
 * Si recibe EXTRA_ID, está en modo edición y muestra el estado.
 */
class FormIncidenciaActivity : AppCompatActivity() {

    private lateinit var binding: ActivityFormIncidenciaBinding
    private lateinit var session: SessionManager
    private lateinit var api: ApiService

    private var idEdicion: Int? = null

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        session = SessionManager(this)

        if (!session.haySesionValida()) {
            volverAlLoginPorSesion()
            return
        }

        binding = ActivityFormIncidenciaBinding.inflate(layoutInflater)
        setContentView(binding.root)
        supportActionBar?.setDisplayHomeAsUpEnabled(true)

        api = RetrofitClient.obtener(session)

        idEdicion = intent.getIntExtra(EXTRA_ID, -1).takeIf { it > 0 }

        if (idEdicion != null) {
            title = getString(R.string.editar_incidencia)
            if (savedInstanceState == null) {
                binding.editTitulo.setText(intent.getStringExtra(EXTRA_TITULO))
                binding.editDescripcion.setText(intent.getStringExtra(EXTRA_DESCRIPCION))
                val resuelta = intent.getStringExtra(EXTRA_ESTADO) == Estados.RESUELTA
                binding.grupoEstado.check(if (resuelta) R.id.radioResuelta else R.id.radioAbierta)
            }
            binding.panelEstado.visibility = View.VISIBLE
        } else {
            title = getString(R.string.nueva_incidencia)
        }

        binding.botonGuardar.setOnClickListener { guardar() }
    }

    override fun onOptionsItemSelected(item: MenuItem): Boolean {
        if (item.itemId == android.R.id.home) {
            finish()
            return true
        }
        return super.onOptionsItemSelected(item)
    }

    private fun guardar() {
        val titulo = binding.editTitulo.text?.toString()?.trim().orEmpty()
        val descripcion = binding.editDescripcion.text?.toString()?.trim().orEmpty()

        if (!validar(titulo, descripcion)) return

        binding.textoMensaje.visibility = View.GONE
        mostrarCargando(true)

        lifecycleScope.launch {
            val id = idEdicion
            val resultado: ApiResultado<Incidencia> = if (id == null) {
                llamarApi { api.crear(CrearIncidenciaRequest(titulo, descripcion)) }
            } else {
                val estado = if (binding.grupoEstado.checkedRadioButtonId == R.id.radioResuelta) {
                    Estados.RESUELTA
                } else {
                    Estados.ABIERTA
                }
                llamarApi { api.actualizar(id, ActualizarIncidenciaRequest(titulo, descripcion, estado)) }
            }

            mostrarCargando(false)

            when (resultado) {
                is ApiResultado.Exito -> {
                    val mensaje = if (id == null) R.string.incidencia_creada else R.string.incidencia_actualizada
                    Toast.makeText(this@FormIncidenciaActivity, mensaje, Toast.LENGTH_SHORT).show()
                    setResult(RESULT_OK)
                    finish()
                }
                is ApiResultado.Validacion -> {
                    // Muestra los errores del servidor junto a cada campo.
                    resultado.errores["titulo"]?.firstOrNull()?.let { binding.layoutTitulo.error = it }
                    resultado.errores["descripcion"]?.firstOrNull()?.let { binding.layoutDescripcion.error = it }
                    mostrarMensaje(resultado.mensaje)
                }
                is ApiResultado.SesionInvalida -> volverAlLoginPorSesion(resultado.mensaje)
                is ApiResultado.SinConexion -> mostrarMensaje(resultado.mensaje)
                is ApiResultado.Error -> mostrarMensaje(resultado.mensaje)
            }
        }
    }

    /** Validación local: título y descripción obligatorios y con largo máximo. */
    private fun validar(titulo: String, descripcion: String): Boolean {
        binding.layoutTitulo.error = when {
            titulo.isEmpty() -> getString(R.string.titulo_obligatorio)
            titulo.length > 100 -> getString(R.string.titulo_largo)
            else -> null
        }
        binding.layoutDescripcion.error = when {
            descripcion.isEmpty() -> getString(R.string.descripcion_obligatoria)
            descripcion.length > 1000 -> getString(R.string.descripcion_larga)
            else -> null
        }
        return binding.layoutTitulo.error == null && binding.layoutDescripcion.error == null
    }

    private fun mostrarCargando(cargando: Boolean) {
        binding.panelCargando.visibility = if (cargando) View.VISIBLE else View.GONE
        binding.botonGuardar.isEnabled = !cargando
        binding.editTitulo.isEnabled = !cargando
        binding.editDescripcion.isEnabled = !cargando
    }

    private fun mostrarMensaje(mensaje: String) {
        binding.textoMensaje.text = mensaje
        binding.textoMensaje.visibility = View.VISIBLE
    }

    companion object {
        const val EXTRA_ID = "id"
        const val EXTRA_TITULO = "titulo"
        const val EXTRA_DESCRIPCION = "descripcion"
        const val EXTRA_ESTADO = "estado"
    }
}
