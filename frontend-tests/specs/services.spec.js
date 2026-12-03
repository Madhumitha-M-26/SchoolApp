describe('CourseService', function () {
  var CourseService, $httpBackend;
  beforeEach(module('schoolApp'));
  beforeEach(inject(function (_CourseService_, _$httpBackend_) { CourseService = _CourseService_; $httpBackend = _$httpBackend_; }));
  afterEach(function () { $httpBackend.verifyNoOutstandingExpectation(); $httpBackend.verifyNoOutstandingRequest(); });

  it('returns courses on successful response', function () {
    var result;
    $httpBackend.expectGET('/api/courses').respond(200, [{ id: 1, title: 'Math' }]);
    CourseService.getAll().then(function (d) { result = d; });
    $httpBackend.flush();
    expect(result.length).toBe(1);
    expect(result[0].title).toBe('Math');
  });
  it('rejects on a 500 error response', function () {
    var failed = false;
    $httpBackend.expectGET('/api/courses').respond(500, 'Database error.');
    CourseService.getAll().catch(function () { failed = true; });
    $httpBackend.flush();
    expect(failed).toBe(true);
  });
  it('POSTs a new course', function () {
    $httpBackend.expectPOST('/api/courses', { title: 'Art' }).respond(201, { id: 2, title: 'Art' });
    CourseService.create({ title: 'Art' }); $httpBackend.flush();
  });
});

describe('AuthService', function () {
  var AuthService, $httpBackend;
  beforeEach(module('schoolApp'));
  beforeEach(inject(function (_AuthService_, _$httpBackend_) { AuthService = _AuthService_; $httpBackend = _$httpBackend_; AuthService.logout(); }));
  afterEach(function () { AuthService.logout(); });

  it('stores token and role on successful login', function () {
    $httpBackend.expectPOST('/api/auth/login').respond(200, { token: 'abc', role: 'Teacher', name: 'Tina' });
    AuthService.login({ email: 'a@b.com', password: 'x' }); $httpBackend.flush();
    expect(AuthService.getToken()).toBe('abc');
    expect(AuthService.getRole()).toBe('Teacher');
    expect(AuthService.isLoggedIn()).toBe(true);
  });
  it('does not store a token when login fails (401)', function () {
    var failed = false;
    $httpBackend.expectPOST('/api/auth/login').respond(401, 'Invalid email or password.');
    AuthService.login({ email: 'a@b.com', password: 'bad' }).catch(function () { failed = true; });
    $httpBackend.flush();
    expect(failed).toBe(true);
    expect(AuthService.isLoggedIn()).toBe(false);
  });
  it('interceptor adds Bearer token to requests', inject(function ($http) {
    window.localStorage.setItem('token', 'tok123');
    $httpBackend.expectGET('/x', function (h) { return h.Authorization === 'Bearer tok123'; }).respond(200, {});
    $http.get('/x'); $httpBackend.flush();
  }));
});
