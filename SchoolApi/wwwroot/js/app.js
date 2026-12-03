angular.module('schoolApp', [])

.factory('AuthService', function ($http, $window) {
  var ls = $window.localStorage;
  return {
    login: function (c) {
      return $http.post('/api/auth/login', c).then(function (r) {
        ls.setItem('token', r.data.token); ls.setItem('role', r.data.role); ls.setItem('name', r.data.name);
        return r.data;
      });
    },
    register: function (d) { return $http.post('/api/auth/register', d); },
    logout: function () { ls.removeItem('token'); ls.removeItem('role'); ls.removeItem('name'); },
    getToken: function () { return ls.getItem('token'); },
    getRole: function () { return ls.getItem('role'); },
    getName: function () { return ls.getItem('name'); },
    isLoggedIn: function () { return !!ls.getItem('token'); }
  };
})

.factory('AuthInterceptor', function ($window) {
  return { request: function (cfg) {
    var t = $window.localStorage.getItem('token');
    if (t) { cfg.headers.Authorization = 'Bearer ' + t; }
    return cfg;
  } };
})
.config(function ($httpProvider) { $httpProvider.interceptors.push('AuthInterceptor'); })

.factory('CourseService', function ($http) {
  var url = '/api/courses';
  return {
    getAll: function () { return $http.get(url).then(function (r) { return r.data; }); },
    create: function (c) { return $http.post(url, c).then(function (r) { return r.data; }); },
    update: function (c) { return $http.put(url + '/' + c.id, c); },
    remove: function (id) { return $http['delete'](url + '/' + id); }
  };
})


.controller('AuthController', function (AuthService, $window) {
  var vm = this;
  vm.mode = 'login'; vm.form = {}; vm.error = null; vm.message = null; vm.busy = false;
  vm.loggedIn = AuthService.isLoggedIn;
  function friendly(e, fallback) {
    if (e && (e.status === -1 || e.status === 0)) { return "Can't reach the server. Make sure the app is still running."; }
    return (e && typeof e.data === 'string' && e.data) ? e.data : fallback;
  }
  vm.toggle = function () { vm.mode = vm.mode === 'login' ? 'register' : 'login'; vm.error = vm.message = null; };
  vm.submit = function () {
    vm.error = vm.message = null; var f = vm.form;
    if (!f.email || !f.password) { vm.error = 'Please enter your email and password.'; return; }
    if (vm.mode === 'register') {
      if (!f.name || !f.dob || !f.designation) { vm.error = 'Please fill in your name, date of birth and role.'; return; }
      if (f.password.length < 6) { vm.error = 'Password must be at least 6 characters.'; return; }
    }
    vm.busy = true;
    if (vm.mode === 'login') {
      AuthService.login({ email: f.email, password: f.password })
        .catch(function (e) { vm.error = friendly(e, 'Login failed. Please try again.'); })
        .finally(function () { vm.busy = false; });
    } else {
      AuthService.register(f)
        .then(function () { vm.message = 'Account created. You can sign in now.'; vm.mode = 'login'; vm.form = { email: f.email }; })
        .catch(function (e) { vm.error = friendly(e, 'Registration failed. Please try again.'); })
        .finally(function () { vm.busy = false; });
    }
  };
  vm.logout = function () { AuthService.logout(); $window.location.reload(); };
})

.controller('CourseController', function (CourseService, AuthService, $timeout) {
  var vm = this;
  var palette = ['#5b3df5', '#ff6b6b', '#20c9a6', '#ffb020', '#3da5ff', '#e85db0'];
  vm.courses = []; vm.error = null; vm.form = {}; vm.loading = true; vm.saving = false;
  vm.search = ''; vm.showForm = false; vm.formError = null; vm.toDelete = null; vm.toast = null;
  vm.role = AuthService.getRole; vm.name = AuthService.getName;
  vm.isTeacher = function () { return AuthService.getRole() === 'Teacher'; };

  vm.firstName = function () { return String(AuthService.getName() || '').split(' ')[0]; };
  vm.initials = function () {
    return String(AuthService.getName() || '?').split(' ').map(function (w) { return w.charAt(0); }).join('').slice(0, 2).toUpperCase();
  };
  vm.greeting = function () { var h = new Date().getHours(); return h < 12 ? 'Good morning' : (h < 17 ? 'Good afternoon' : 'Good evening'); };
  vm.color = function (c) { var s = c.title || '', h = 0; for (var i = 0; i < s.length; i++) { h = (h * 31 + s.charCodeAt(i)) % 1000; } return palette[h % palette.length]; };
  vm.initial = function (c) { return (String(c.title || '?').trim().charAt(0) || '?').toUpperCase(); };
  vm.matches = function (c) { var q = (vm.search || '').toLowerCase(); return !q || ((c.title || '') + ' ' + (c.description || '')).toLowerCase().indexOf(q) > -1; };
  vm.visibleCount = function () { return vm.courses.filter(vm.matches).length; };

  vm.notify = function (text, type) { vm.toast = { text: text, type: type || 'ok' }; $timeout(function () { vm.toast = null; }, 3500); };
  function why(e, fallback) {
    if (e && (e.status === -1 || e.status === 0)) { return "Can't reach the server. Make sure the app is still running."; }
    if (e && e.status === 401) { return 'Your session has expired. Please sign out and sign in again.'; }
    if (e && e.status === 403) { return 'Only teachers can do that.'; }
    return fallback;
  }

  vm.load = function () {
    vm.loading = true;
    CourseService.getAll().then(function (d) { vm.courses = d; vm.error = null; })
      .catch(function (e) { vm.error = why(e, 'Could not load courses.'); })
      .finally(function () { vm.loading = false; });
  };
  vm.openForm = function (c) { if (!vm.isTeacher()) { return; } vm.form = c ? angular.copy(c) : {}; vm.formError = null; vm.showForm = true; };
  vm.closeForm = function () { vm.showForm = false; vm.formError = null; vm.form = {}; };
  vm.edit = vm.openForm;
  vm.reset = vm.closeForm;
  vm.save = function () {
    if (!vm.isTeacher()) { return; }
    if (!vm.form.title || !String(vm.form.title).trim()) { vm.formError = 'Please enter a course title.'; return; }
    var editing = !!vm.form.id; vm.saving = true;
    var p = editing ? CourseService.update(vm.form) : CourseService.create(vm.form);
    p.then(function () { vm.closeForm(); vm.notify(editing ? 'Changes saved.' : 'Course added.'); vm.load(); })
      .catch(function (e) { vm.formError = why(e, 'Could not save the course. Please try again.'); vm.error = null; })
      .finally(function () { vm.saving = false; });
  };
  vm.askDelete = function (c) { if (vm.isTeacher()) { vm.toDelete = c; } };
  vm.cancelDelete = function () { vm.toDelete = null; };
  vm.confirmDelete = function () { var c = vm.toDelete; vm.toDelete = null; if (c) { vm.remove(c); } };
  vm.remove = function (c) {
    if (!vm.isTeacher()) { return; }
    CourseService.remove(c.id).then(function () { vm.notify('Course deleted.'); vm.load(); })
      .catch(function (e) { vm.notify(why(e, 'Could not delete the course.'), 'err'); });
  };
  vm.load();
});
