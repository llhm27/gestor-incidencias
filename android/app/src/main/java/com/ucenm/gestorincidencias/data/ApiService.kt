package com.ucenm.gestorincidencias.data

import retrofit2.Response
import retrofit2.http.Body
import retrofit2.http.DELETE
import retrofit2.http.GET
import retrofit2.http.PATCH
import retrofit2.http.POST
import retrofit2.http.PUT
import retrofit2.http.Path

/**
 * Endpoints de la API REST. El token Bearer lo agrega automáticamente
 * el interceptor configurado en [RetrofitClient].
 */
interface ApiService {

    @POST("api/auth/login")
    suspend fun login(@Body request: LoginRequest): Response<LoginResponse>

    @GET("api/incidencias")
    suspend fun listar(): Response<List<Incidencia>>

    @GET("api/incidencias/{id}")
    suspend fun obtener(@Path("id") id: Int): Response<Incidencia>

    @POST("api/incidencias")
    suspend fun crear(@Body request: CrearIncidenciaRequest): Response<Incidencia>

    @PUT("api/incidencias/{id}")
    suspend fun actualizar(
        @Path("id") id: Int,
        @Body request: ActualizarIncidenciaRequest
    ): Response<Incidencia>

    @PATCH("api/incidencias/{id}/estado")
    suspend fun cambiarEstado(
        @Path("id") id: Int,
        @Body request: CambiarEstadoRequest
    ): Response<Incidencia>

    @DELETE("api/incidencias/{id}")
    suspend fun eliminar(@Path("id") id: Int): Response<Unit>
}
