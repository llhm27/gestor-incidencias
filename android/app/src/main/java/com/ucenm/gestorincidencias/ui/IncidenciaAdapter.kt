package com.ucenm.gestorincidencias.ui

import android.view.LayoutInflater
import android.view.ViewGroup
import androidx.core.content.ContextCompat
import androidx.recyclerview.widget.RecyclerView
import com.ucenm.gestorincidencias.R
import com.ucenm.gestorincidencias.data.Incidencia
import com.ucenm.gestorincidencias.databinding.ItemIncidenciaBinding

/**
 * Adaptador del listado. Cada tarjeta muestra la incidencia con un diseño moderno
 * y permite editarla, cambiar su estado y eliminarla.
 */
class IncidenciaAdapter(
    private val alTocar: (Incidencia) -> Unit,
    private val alCambiarEstado: (Incidencia) -> Unit,
    private val alEliminar: (Incidencia) -> Unit
) : RecyclerView.Adapter<IncidenciaAdapter.ViewHolder>() {

    private val incidencias = mutableListOf<Incidencia>()

    fun actualizar(nuevas: List<Incidencia>) {
        incidencias.clear()
        incidencias.addAll(nuevas)
        notifyDataSetChanged()
    }

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ViewHolder {
        val binding = ItemIncidenciaBinding.inflate(LayoutInflater.from(parent.context), parent, false)
        return ViewHolder(binding)
    }

    override fun onBindViewHolder(holder: ViewHolder, position: Int) = holder.mostrar(incidencias[position])

    override fun getItemCount(): Int = incidencias.size

    inner class ViewHolder(private val binding: ItemIncidenciaBinding) : RecyclerView.ViewHolder(binding.root) {

        fun mostrar(incidencia: Incidencia) {
            val contexto = binding.root.context

            binding.textoTitulo.text = incidencia.titulo
            binding.textoDescripcion.text = incidencia.descripcion
            binding.textoId.text = "#${incidencia.id}"
            binding.textoEstado.text = incidencia.estado

            if (incidencia.estaResuelta) {
                binding.textoEstado.setBackgroundResource(R.drawable.fondo_badge_resuelta)
                binding.textoEstado.setTextColor(ContextCompat.getColor(contexto, R.color.resuelta_texto))

                binding.botonEstado.text = contexto.getString(R.string.reabrir)
                binding.botonEstado.setIconResource(R.drawable.ic_refresh)
                binding.botonEstado.setIconTintResource(R.color.abierta_texto)
                binding.botonEstado.setStrokeColorResource(R.color.abierta_texto)
                binding.botonEstado.setTextColor(ContextCompat.getColor(contexto, R.color.abierta_texto))
            } else {
                binding.textoEstado.setBackgroundResource(R.drawable.fondo_badge_abierta)
                binding.textoEstado.setTextColor(ContextCompat.getColor(contexto, R.color.abierta_texto))

                binding.botonEstado.text = contexto.getString(R.string.marcar_resuelta)
                binding.botonEstado.setIconResource(R.drawable.ic_check)
                binding.botonEstado.setIconTintResource(R.color.resuelta_texto)
                binding.botonEstado.setStrokeColorResource(R.color.resuelta_texto)
                binding.botonEstado.setTextColor(ContextCompat.getColor(contexto, R.color.resuelta_texto))
            }

            binding.root.setOnClickListener { alTocar(incidencia) }
            binding.botonEstado.setOnClickListener { alCambiarEstado(incidencia) }
            binding.botonEliminar.setOnClickListener { alEliminar(incidencia) }
        }
    }
}
