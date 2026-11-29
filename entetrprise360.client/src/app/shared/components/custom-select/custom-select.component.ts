import { Component, Input, Output, EventEmitter, ElementRef, HostListener, forwardRef, ViewChild } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

export interface SelectOption {
  label: string;
  value: any;
  sublabel?: string;
  icon?: string;
  badge?: string;
}

@Component({
  selector: 'app-custom-select',
  templateUrl: './custom-select.component.html',
  styleUrls: ['./custom-select.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CustomSelectComponent),
      multi: true
    }
  ]
})
export class CustomSelectComponent implements ControlValueAccessor {
  @Input() options: (SelectOption | string | number)[] = [];
  @Input() value: any = null;
  @Input() placeholder: string = 'Select option...';
  @Input() searchable: boolean = false;
  @Input() disabled: boolean = false;
  @Input() isError: boolean = false;
  @Input() clearable: boolean = false;
  @Input() size: 'sm' | 'md' | 'lg' = 'md';
  @Input() theme: 'admin' | 'manager' | 'employee' | 'default' = 'default';

  @Output() valueChange = new EventEmitter<any>();
  @ViewChild('searchInput') searchInputElement?: ElementRef<HTMLInputElement>;

  isOpen: boolean = false;
  searchTerm: string = '';

  private onChange: (val: any) => void = () => {};
  private onTouched: () => void = () => {};

  constructor(private elementRef: ElementRef) {}

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event): void {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.close();
    }
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    if (this.isOpen) {
      this.close();
    }
  }

  // ControlValueAccessor methods
  writeValue(val: any): void {
    this.value = val;
  }

  registerOnChange(fn: (val: any) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState?(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  get normalizedOptions(): SelectOption[] {
    if (!this.options || !Array.isArray(this.options)) return [];
    return this.options.map(opt => {
      if (typeof opt === 'object' && opt !== null && 'label' in opt) {
        return opt as SelectOption;
      }
      return {
        label: String(opt),
        value: opt
      };
    });
  }

  get selectedOption(): SelectOption | undefined {
    return this.normalizedOptions.find(o => o.value === this.value);
  }

  get selectedLabel(): string {
    const sel = this.selectedOption;
    return sel ? sel.label : '';
  }

  get filteredOptions(): SelectOption[] {
    const all = this.normalizedOptions;
    if (!this.searchable || !this.searchTerm.trim()) {
      return all;
    }
    const term = this.searchTerm.toLowerCase().trim();
    return all.filter(o => 
      o.label.toLowerCase().includes(term) || 
      (o.sublabel && o.sublabel.toLowerCase().includes(term))
    );
  }

  toggleOpen(): void {
    if (this.disabled) return;
    this.isOpen = !this.isOpen;
    if (this.isOpen) {
      this.searchTerm = '';
      if (this.searchable) {
        setTimeout(() => {
          this.searchInputElement?.nativeElement.focus();
        }, 50);
      }
    } else {
      this.onTouched();
    }
  }

  close(): void {
    if (this.isOpen) {
      this.isOpen = false;
      this.onTouched();
    }
  }

  selectOption(opt: SelectOption, event?: Event): void {
    if (event) {
      event.stopPropagation();
    }
    this.value = opt.value;
    this.onChange(this.value);
    this.valueChange.emit(this.value);
    this.isOpen = false;
    this.onTouched();
  }

  clearSelection(event: Event): void {
    event.stopPropagation();
    this.value = null;
    this.onChange(null);
    this.valueChange.emit(null);
    this.onTouched();
  }
}
