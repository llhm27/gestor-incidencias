package com.ucenm.gestorincidencias.ui

import android.content.Intent
import android.os.Bundle
import android.view.View
import android.view.inputmethod.EditorInfo
import android.widget.EditText
import android.widget.LinearLayout
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import com.google.android.material.dialog.MaterialAlertDialogBuilder
import com.ucenm.gestorincidencias.R
import com.ucenm.gestorincidencias.data.ApiResultado
import com.ucenm.gestorincidencias.data.LoginRequest
import com.ucenm.gestorincidencias.data.RetrofitClient
import com.ucenm.gestorincidencias.data.SessionManager
import com.ucenm.gestorincidencias.data.llamarApi
import com.ucenm.gestorincidencias.databinding.ActivityLoginBinding
import kotlinx.coroutines.launch

/**
 * Pantalla de inicio de sesión. Envía usuario y contraseña a POST /api/auth/login
 * y guarda el JWT que devuelve la API.
 */
class LoginActivity : AppCompatActivity() {

    private lateinit var binding: ActivityLoginBinding
    private lateinit var session: SessionManager

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        session = SessionManager(this)

        // Si ya hay un token vigente, entra directo al listado.
        if (session.haySesionValida()) {
            abrirListado()
            return
        }

        binding = ActivityLoginBinding.inflate(layoutInflater)
        setContentView(binding.root)

        // Mensaje cuando se llega aquí por sesión inválida o expirada.
        intent.getStringExtra(EXTRA_MENSAJE)?.let { mostrarMensaje(it) }

        mostrarServidor()

        binding.botonLogin.setOnClickListener { iniciarSesion() }
        binding.editPassword.setOnEditorActionListener { _, accion, _ ->
            if (accion == EditorInfo.IME_ACTION_DONE) {
                iniciarSesion()
                true
            } else {
                false
            }
        }
        binding.botonServidor.setOnClickListener { mostrarDialogoServidor() }
    }

    private fun iniciarSesion() {
        val usuario = binding.editUsuario.text?.toString()?.trim().orEmpty()
        val password = binding.editPassword.text?.toString().orEmpty()

        // Validación en la app antes de llamar a la API.
        binding.layoutUsuario.error = if (usuario.isEmpty()) getString(R.string.usuario_obligatorio) else null
        binding.layoutPassword.error = if (password.isEmpty()) getString(R.string.contrasena_obligatoria) else null
        if (usuario.isEmpty() || password.isEmpty()) return

        ocultarMensaje()
        mostrarCargando(true)

        lifecycleScope.launch {
            val api = RetrofitClient.obtener(session)
            val resultado = llamarApi { api.login(LoginRequest(usuario, password)) }
            mostrarCargando(false)

            when (resultado) {
                is ApiResultado.Exito -> {
                    session.guardarSesion(resultado.datos.token, resultado.datos.usuario)
                    abrirListado()
                }
                is ApiResultado.SesionInvalida -> mostrarMensaje(resultado.mensaje)
                is ApiResultado.Validacion -> mostrarMensaje(resultado.mensaje)
                is ApiResultado.SinConexion -> mostrarMensaje(resultado.mensaje)
                is ApiResultado.Error -> mostrarMensaje(resultado.mensaje)
            }
        }
    }

    private fun abrirListado() {
        startActivity(Intent(this, IncidenciasActivity::class.java))
        finish()
    }

    private fun mostrarCargando(cargando: Boolean) {
        binding.panelCargando.visibility = if (cargando) View.VISIBLE else View.GONE
        binding.botonLogin.isEnabled = !cargando
        binding.editUsuario.isEnabled = !cargando
        binding.editPassword.isEnabled = !cargando
    }

    private fun mostrarMensaje(mensaje: String) {
        binding.textoMensaje.text = mensaje
        binding.textoMensaje.visibility = View.VISIBLE
    }

    private fun ocultarMensaje() {
        binding.textoMensaje.visibility = View.GONE
    }

    private fun mostrarServidor() {
        binding.textoServidor.text = getString(R.string.servidor_actual, session.baseUrl)
    }

    /** Permite cambiar la URL de la API sin recompilar (útil con un teléfono físico). */
    private fun mostrarDialogoServidor() {
        val campo = EditText(this).apply {
            setText(session.baseUrl)
            hint = getString(R.string.url_ayuda)
            setSingleLine()
        }
        val contenedor = LinearLayout(this).apply {
            val margen = (20 * resources.displayMetrics.density).toInt()
            setPadding(margen, margen / 2, margen, 0)
            addView(campo, LinearLayout.LayoutParams(
                LinearLayout.LayoutParams.MATCH_PARENT,
                LinearLayout.LayoutParams.WRAP_CONTENT
            ))
        }

        MaterialAlertDialogBuilder(this)
            .setTitle(R.string.url_servidor)
            .setMessage(R.string.url_ayuda)
            .setView(contenedor)
            .setPositiveButton(R.string.guardar) { _, _ ->
                val url = campo.text.toString().trim()
                if (url.startsWith("http://") || url.startsWith("https://")) {
                    session.baseUrl = url
                    mostrarServidor()
                } else {
                    mostrarMensaje(getString(R.string.url_invalida))
                }
            }
            .setNegativeButton(R.string.cancelar, null)
            .show()
    }

    companion object {
        const val EXTRA_MENSAJE = "mensaje"
    }
}
