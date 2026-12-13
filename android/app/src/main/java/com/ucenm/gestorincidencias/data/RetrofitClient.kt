package com.ucenm.gestorincidencias.data

import com.ucenm.gestorincidencias.BuildConfig
import okhttp3.Interceptor
import okhttp3.OkHttpClient
import okhttp3.logging.HttpLoggingInterceptor
import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory
import java.util.concurrent.TimeUnit

/**
 * Crea el cliente Retrofit. Un interceptor de OkHttp agrega
 * "Authorization: Bearer <token>" a cada petición cuando hay sesión.
 */
object RetrofitClient {

    @Volatile
    private var api: ApiService? = null

    @Volatile
    private var urlActual: String? = null

    fun obtener(session: SessionManager): ApiService {
        val url = session.baseUrl
        val existente = api
        if (existente != null && url == urlActual) {
            return existente
        }

        synchronized(this) {
            val interceptorAuth = Interceptor { cadena ->
                val solicitud = cadena.request()
                val token = session.token
                val conToken = if (token != null && !solicitud.url.encodedPath.endsWith("/auth/login")) {
                    solicitud.newBuilder()
                        .header("Authorization", "Bearer $token")
                        .build()
                } else {
                    solicitud
                }
                cadena.proceed(conToken)
            }

            val logging = HttpLoggingInterceptor().apply {
                level = if (BuildConfig.DEBUG) HttpLoggingInterceptor.Level.BODY else HttpLoggingInterceptor.Level.NONE
            }

            val cliente = OkHttpClient.Builder()
                .addInterceptor(interceptorAuth)
                .addInterceptor(logging)
                .connectTimeout(10, TimeUnit.SECONDS)
                .readTimeout(15, TimeUnit.SECONDS)
                .build()

            val nuevo = Retrofit.Builder()
                .baseUrl(url)
                .client(cliente)
                .addConverterFactory(GsonConverterFactory.create())
                .build()
                .create(ApiService::class.java)

            api = nuevo
            urlActual = url
            return nuevo
        }
    }
}
