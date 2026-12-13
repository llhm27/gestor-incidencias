package com.ucenm.gestorincidencias.data

// Modelos que viajan en JSON entre la app y la API.

data class LoginRequest(
    val usuario: String,
    val password: String
)

data class LoginResponse(
    val token: String,
    val tipoToken: String?,
    val expiraEn: String?,
    val usuario: String?
)

data class Incidencia(
    val id: Int,
    val titulo: String,
    val descripcion: String,
    val estado: String,
    val fechaCreacion: String?,
    val fechaActualizacion: String?
) {
    val estaResuelta: Boolean get() = estado == Estados.RESUELTA
}

data class CrearIncidenciaRequest(
    val titulo: String,
    val descripcion: String
)

data class ActualizarIncidenciaRequest(
    val titulo: String,
    val descripcion: String,
    val estado: String
)

data class CambiarEstadoRequest(
    val estado: String
)

/** Formato de error de la API: { "mensaje": "...", "errores": { "titulo": ["..."] } } */
data class ErrorResponse(
    val mensaje: String?,
    val errores: Map<String, List<String>>?
)

object Estados {
    const val ABIERTA = "Abierta"
    const val RESUELTA = "Resuelta"
}
