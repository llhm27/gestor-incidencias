package com.ucenm.gestorincidencias.ui

import android.app.Activity
import android.content.Intent
import com.ucenm.gestorincidencias.R
import com.ucenm.gestorincidencias.data.SessionManager

/**
 * Cierra la sesión y vuelve al login mostrando por qué (sesión inválida o expirada).
 */
fun Activity.volverAlLoginPorSesion(mensaje: String? = null) {
    SessionManager(this).cerrarSesion()
    val intent = Intent(this, LoginActivity::class.java).apply {
        putExtra(LoginActivity.EXTRA_MENSAJE, mensaje ?: getString(R.string.sesion_expirada))
        flags = Intent.FLAG_ACTIVITY_NEW_TASK or Intent.FLAG_ACTIVITY_CLEAR_TASK
    }
    startActivity(intent)
    finish()
}
