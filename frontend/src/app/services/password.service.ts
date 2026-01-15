import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PasswordService {
  private apiUrl = 'http://localhost:5148/generate-password';

  constructor(private http: HttpClient) {}

  generatePassword(options: {
    length: number;
    includeUpper: boolean;
    includeLower: boolean;
    includeNumbers: boolean;
    includeSymbols: boolean;
    minNumbers: number;
    minSpecialChars: number;
  }): Observable<string> {
    const params = new HttpParams()
      .set('length', options.length.toString())
      .set('includeUpper', options.includeUpper.toString())
      .set('includeLower', options.includeLower.toString())
      .set('includeNumbers', options.includeNumbers.toString())
      .set('includeSymbols', options.includeSymbols.toString())
      .set('minNumbers', options.minNumbers.toString())
      .set('minSpecialChars', options.minSpecialChars.toString());

    return this.http.get(this.apiUrl, {
      params,
      responseType: 'text'
    });
  }
}