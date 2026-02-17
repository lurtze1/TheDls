import { createRouter, createWebHistory } from 'vue-router';
import type { RouteRecordRaw } from 'vue-router';
import { useAuth } from '@/composables/useAuth';

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    name: 'home',
    component: () => import('@/views/HomeView.vue')
  },
  {
    path: '/login',
    name: 'login',
    component: () => import('@/views/LoginView.vue'),
    meta: { guestOnly: true }
  },
  {
    path: '/play',
    name: 'play',
    component: () => import('@/views/PlayView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/admin',
    name: 'admin',
    component: () => import('@/views/AdminView.vue'),
    meta: { requiresAuth: true, requiresAdmin: true }
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

router.beforeEach(async (to, _from, next) => {
  const { isAuthenticated, isAdmin, initialize, isLoading } = useAuth();

  // Wait for auth to initialize
  await initialize();

  // Wait for loading to complete
  while (isLoading.value) {
    await new Promise(resolve => setTimeout(resolve, 50));
  }

  // Check if route requires authentication
  if (to.meta.requiresAuth && !isAuthenticated.value) {
    return next({ name: 'login', query: { returnUrl: to.fullPath } });
  }

  // Check if route requires admin
  if (to.meta.requiresAdmin && !isAdmin.value) {
    return next({ name: 'home' });
  }

  // Redirect authenticated users away from guest-only pages
  if (to.meta.guestOnly && isAuthenticated.value) {
    return next({ name: 'home' });
  }

  next();
});

export default router;
