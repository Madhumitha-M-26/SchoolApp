describe('CourseController', function () {
  var $controller, $q, $rootScope, courseSvc;
  beforeEach(module('schoolApp'));
  beforeEach(inject(function (_$controller_, _$q_, _$rootScope_) { $controller = _$controller_; $q = _$q_; $rootScope = _$rootScope_; }));

  function make(role, getAllResult) {
    courseSvc = { getAll: jasmine.createSpy('getAll').and.returnValue(getAllResult),
      create: jasmine.createSpy('create').and.returnValue($q.resolve({})),
      update: jasmine.createSpy('update'), remove: jasmine.createSpy('remove') };
    return $controller('CourseController', { CourseService: courseSvc,
      AuthService: { getRole: function () { return role; }, getName: function () { return 'U'; } } });
  }

  it('loads courses on success', function () {
    var vm = make('Student', $q.resolve([{ id: 1, title: 'Math' }])); $rootScope.$digest();
    expect(vm.courses.length).toBe(1); expect(vm.error).toBeNull();
  });
  it('sets an error message on failure', function () {
    var vm = make('Student', $q.reject({ status: 500 })); $rootScope.$digest();
    expect(vm.error).toBe('Could not load courses.');
  });
  it('Teacher sees CRUD controls (isTeacher true)', function () {
    var vm = make('Teacher', $q.resolve([])); $rootScope.$digest();
    expect(vm.isTeacher()).toBe(true);
  });
  it('Student is read-only: isTeacher false and save()/remove() make no API calls', function () {
    var vm = make('Student', $q.resolve([])); $rootScope.$digest();
    expect(vm.isTeacher()).toBe(false);
    vm.form = { title: 'Hack' }; vm.save(); vm.remove({ id: 1 });
    expect(courseSvc.create).not.toHaveBeenCalled(); expect(courseSvc.remove).not.toHaveBeenCalled();
  });
  it('shows a friendly message when the server cannot be reached', function () {
    var vm = make('Student', $q.reject({ status: -1 })); $rootScope.$digest();
    expect(vm.error).toContain("Can't reach the server");
  });
  it('Teacher save() with an empty title shows a form error and makes no API call', function () {
    var vm = make('Teacher', $q.resolve([])); $rootScope.$digest();
    vm.form = { title: '   ' }; vm.save();
    expect(vm.formError).toBe('Please enter a course title.');
    expect(courseSvc.create).not.toHaveBeenCalled();
  });
  it('Teacher save() creates a course and reloads', function () {
    var vm = make('Teacher', $q.resolve([])); $rootScope.$digest();
    vm.form = { title: 'Art' }; vm.save(); $rootScope.$digest();
    expect(courseSvc.create).toHaveBeenCalledWith({ title: 'Art' });
    expect(courseSvc.getAll.calls.count()).toBe(2);
  });
});
