import { TestBed } from '@angular/core/testing';

import { ToolbarDashboard } from './toolbar-dashboard';

describe('ToolbarDashboard', () => {
  let service: ToolbarDashboard;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ToolbarDashboard);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
