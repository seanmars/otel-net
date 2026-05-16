<script setup lang="ts">
import { onMounted, ref } from 'vue'

interface WeatherForecast {
  date: string
  temperatureC: number
  temperatureF: number
  summary: string | null
}

const apiBase = import.meta.env.VITE_API_URL ?? ''
const forecasts = ref<WeatherForecast[]>([])
const error = ref<string | null>(null)
const loading = ref(false)

async function load() {
  loading.value = true
  error.value = null
  try {
    const res = await fetch(`${apiBase}/WeatherForecast`)
    if (!res.ok) throw new Error(`HTTP ${res.status}`)
    forecasts.value = await res.json()
  } catch (e) {
    error.value = e instanceof Error ? e.message : String(e)
  } finally {
    loading.value = false
  }
}

onMounted(load)
</script>

<template>
  <section class="weather">
    <header>
      <h1>Weather</h1>
      <small>API: {{ apiBase || '(VITE_API_URL not set)' }}</small>
      <button :disabled="loading" @click="load">{{ loading ? 'Loading...' : 'Reload' }}</button>
    </header>

    <p v-if="error" class="error">Error: {{ error }}</p>

    <table v-else-if="forecasts.length">
      <thead>
        <tr>
          <th>Date</th>
          <th>Temp (C)</th>
          <th>Temp (F)</th>
          <th>Summary</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="f in forecasts" :key="f.date">
          <td>{{ f.date }}</td>
          <td>{{ f.temperatureC }}</td>
          <td>{{ f.temperatureF }}</td>
          <td>{{ f.summary }}</td>
        </tr>
      </tbody>
    </table>

    <p v-else-if="!loading">No data.</p>
  </section>
</template>

<style scoped>
.weather {
  padding: 1rem;
}
header {
  display: flex;
  align-items: baseline;
  gap: 1rem;
  margin-bottom: 1rem;
}
table {
  border-collapse: collapse;
  width: 100%;
}
th,
td {
  padding: 0.4rem 0.8rem;
  border-bottom: 1px solid var(--color-border);
  text-align: left;
}
.error {
  color: tomato;
}
</style>
