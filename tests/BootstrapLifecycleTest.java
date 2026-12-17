public class BootstrapLifecycleTest {
 public static void main(String[] args) {
  String main="net.runelite.client.RuneLite", url="--jav_config=http://127.0.0.1:43700/javconfig.ws";
  check(VoidburnBootstrap.matchesRuneLiteClient(new String[]{main,url},43700));
  check(!VoidburnBootstrap.matchesRuneLiteClient(new String[]{main,url},43701));
  check(!VoidburnBootstrap.matchesRuneLiteClient(new String[]{"net.runelite.launcher.Launcher",url},43700));
  check(!VoidburnBootstrap.matchesRuneLiteClient(new String[]{main},43700));
  check(!VoidburnBootstrap.matchesRuneLiteClient(new String[]{url},43700));
  check(!VoidburnBootstrap.matchesRuneLiteClient(new String[]{main,"--jav_config=http://other:43700/javconfig.ws"},43700));
  check(!VoidburnBootstrap.matchesRuneLiteClient(new String[0],43700));
  System.out.println("7/7 client-session matching checks passed");
 }
 static void check(boolean value){if(!value)throw new AssertionError();}
}
