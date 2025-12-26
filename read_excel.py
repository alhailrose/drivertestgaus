import pandas as pd

# Membaca file Excel
file_path = r'f:\work\client\pelindo\poc-driver-net\checklist-net.xlsx'

# Membaca sheet
df = pd.read_excel(file_path, sheet_name='Sheet1')

print(f"Jumlah baris: {len(df)}")
print(f"\nKolom: {list(df.columns)}")
print("\n" + "="*120)
print("DATA CHECKLIST:")
print("="*120)

# Tampilkan data dengan format yang lebih baik
pd.set_option('display.max_columns', None)
pd.set_option('display.max_rows', None)
pd.set_option('display.width', None)
pd.set_option('display.max_colwidth', None)

print(df.to_string(index=False))
