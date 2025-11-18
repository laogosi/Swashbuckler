<template>
  <Navbar />
  <router-view />
</template>

<script setup>
  import Navbar from './components/Navbar.vue'
</script>

<style>
  body {
    margin: 0;
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
    background-color: #f8f9fa;
  }
</style>
