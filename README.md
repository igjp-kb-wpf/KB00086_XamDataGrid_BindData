# XamDataGrid にデータをバインドする方法

XamDataGrid の `DataSource` プロパティに `DataContext` 経由でコレクションを割り当て、データをバインドするサンプルです。
`Product` クラスのダミーデータを `ObservableCollection<Product>` に格納して `DataContext` に設定し、XAML 側で `DataSource="{Binding}"` と指定しています。
コードビハインドで `DataSource` プロパティに直接代入する方法も、コメントで記載しています。

詳しい解説は、KB 記事「[XamDataGrid にデータをバインドする方法](https://kb.jp.infragistics.com/?p=86)」を参照してください。

## ポイント

- [MainWindow.xaml](XamDataGrid_BindData_CS/MainWindow.xaml): `XamDataGrid` の `DataSource` を `{Binding}` で `DataContext` にバインドしています。
- [MainWindow.xaml.cs](XamDataGrid_BindData_CS/MainWindow.xaml.cs): `Product` クラスの定義、ダミーデータの生成、`DataContext` への設定を行っています。

## 実行方法

Visual Studio でソリューション `XamDataGrid_BindData_CS.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.7.2 で、Infragistics WPF 18.2 のアセンブリ (`InfragisticsWPF4.DataPresenter.v18.2` など) を参照しています。作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
