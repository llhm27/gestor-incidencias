package com.ucenm.gestorincidencias.data

import android.content.Context
import android.util.Base64
import com.ucenm.gestorincidencias.BuildConfig
import org.json.JSONObject

/**
 * Guarda el token JWT y la URL de la API en SharedPreferences.
 * También revisa si el token ya venció leyendo el campo "exp" del JWT.
 */
class SessionManager(context: Context) {

    private val prefs = context.applicationContext
        .getSharedPreferences("sesion_gestor_incidencias", Context.MODE_PRIVATE)

    var token: String?
        get() = prefs.getString(CLAVE_TOKEN, null)
        private set(valor) = prefs.edit().putString(CLAVE_TOKEN, valor).apply()

    var usuario: String?
        get() = prefs.getString(CLAVE_USUARIO, null)
        private set(valor) = prefs.edit().putString(CLAVE_USUARIO, valor).apply()

    /** URL base de la API. Por defecto la de BuildConfig (local.properties o 10.0.2.2). */
    var baseUrl: String
        get() = prefs.getString(CLAVE_URL, null) ?: BuildConfig.API_BASE_URL
        set(valor) {
            val limpia = valor.trim().let { if (it.endsWith("/")) it else "$it/" }
            prefs.edit().putString(CLAVE_URL, limpia).apply()
        }

    fun guardarSesion(token: String, usuario: String?) {
        this.token = token
        this.usuario = usuario
    }

    fun cerrarSesion() {
        prefs.edit().remove(CLAVE_TOKEN).remove(CLAVE_USUARIO).apply()
    }

    /** true si hay token y todavía no vence. */
    fun haySesionValida(): Boolean {
        val actual = token ?: return false
        val expiraEnMillis = leerExpiracion(actual) ?: return false
        return System.currentTimeMillis() < expiraEnMillis
    }

    /** Lee el campo "exp" (segundos desde 1970) del cuerpo del JWT. */
    private fun leerExpiracion(jwt: String): Long? = try {
        val partes = jwt.split(".")
        val cuerpo = String(Base64.decode(partes[1], Base64.URL_SAFE or Base64.NO_WRAP or Base64.NO_PADDING))
        JSONObject(cuerpo).getLong("exp") * 1000
    } catch (e: Exception) {
        null
    }

    private companion object {
        const val CLAVE_TOKEN = "token"
        const val CLAVE_USUARIO = "usuario"
        const val CLAVE_URL = "base_url"
    }
}
