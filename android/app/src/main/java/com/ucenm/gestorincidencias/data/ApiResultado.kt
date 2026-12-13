package com.ucenm.gestorincidencias.data

import com.google.gson.Gson
import retrofit2.Response
import java.io.IOException

/**
 * Resultado de una llamada a la API ya clasificado para la interfaz.
 */
sealed class ApiResultado<out T> {
    data class Exito<T>(val datos: T) : ApiResultado<T>()

    /** 400: datos no válidos. [errores] trae los mensajes por campo (titulo, descripcion...). */
    data class Validacion(val mensaje: String, val errores: Map<String, List<String>>) : ApiResultado<Nothing>()

    /** 401: falta el token, es inválido o expiró. */
    data class SesionInvalida(val mensaje: String) : ApiResultado<Nothing>()

    /** 404 u otro error del servidor. */
    data class Error(val mensaje: String) : ApiResultado<Nothing>()

    /** No se pudo conectar (API apagada, URL incorrecta, sin red). */
    data class SinConexion(val mensaje: String) : ApiResultado<Nothing>()
}

private val gson = Gson()

/**
 * Ejecuta una llamada de Retrofit y convierte la respuesta o la excepción en [ApiResultado].
 */
@Suppress("UNCHECKED_CAST")
suspend fun <T> llamarApi(llamada: suspend () -> Response<T>): ApiResultado<T> {
    return try {
        val respuesta = llamada()
        if (respuesta.isSuccessful) {
            // Un 204 (por ejemplo, DELETE) no trae cuerpo: se devuelve Unit.
            ApiResultado.Exito(respuesta.body() ?: Unit as T)
        } else {
            val error = leerError(respuesta)
            val mensaje = error?.mensaje
            when (respuesta.code()) {
                400 -> ApiResultado.Validacion(mensaje ?: "Datos no válidos.", error?.errores ?: emptyMap())
                401 -> ApiResultado.SesionInvalida(mensaje ?: "Tu sesión es inválida o expiró.")
                404 -> ApiResultado.Error(mensaje ?: "No se encontró el recurso solicitado.")
                else -> ApiResultado.Error(mensaje ?: "Error del servidor (código ${respuesta.code()}).")
            }
        }
    } catch (e: IOException) {
        ApiResultado.SinConexion("No se pudo conectar con la API. Revisa que esté encendida y la URL del servidor.")
    } catch (e: Exception) {
        ApiResultado.Error("Ocurrió un error inesperado: ${e.message ?: "sin detalle"}")
    }
}

private fun leerError(respuesta: Response<*>): ErrorResponse? = try {
    respuesta.errorBody()?.string()?.let { gson.fromJson(it, ErrorResponse::class.java) }
} catch (e: Exception) {
    null
}
