'use strict';

angular.module('requestApp', ['ngRoute'])
  .config(['$routeProvider', '$httpProvider', function($routeProvider, $httpProvider) {
    $routeProvider
      .when('/login', {
        templateUrl: 'views/login.html',
        controller: 'LoginCtrl'
      })
      .when('/requests', {
        templateUrl: 'views/request-list.html',
        controller: 'RequestListCtrl'
      })
      .when('/requests/new', {
        templateUrl: 'views/request-create.html',
        controller: 'RequestCreateCtrl'
      })
      .when('/requests/:id', {
        templateUrl: 'views/request-detail.html',
        controller: 'RequestDetailCtrl'
      })
      .when('/admin/users', {
        templateUrl: 'views/admin-users.html',
        controller: 'AdminUsersCtrl'
      })
      .otherwise({ redirectTo: '/login' });

    $httpProvider.interceptors.push(['$q', '$location', 'AuthService', function($q, $location, AuthService) {
      return {
        request: function(config) {
          const user = AuthService.getUser();
          if (user) {
            config.headers['X-User-Id'] = user.userId;
          }
          return config;
        },
        responseError: function(response) {
          if (response.status === 401 || response.status === 403) {
            AuthService.clear();
            $location.path('/login');
          }
          return $q.reject(response);
        }
      };
    }]);
  }]);
