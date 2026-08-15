using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Audio1;

public partial class Form1 : Form
{
 private WaveOut outputDevice;
 private AudioFileReader audioFile;
 DateTime time = DateTime.Now;


 public Form1()
 {
  InitializeComponent();
 }

 private void btnPlay_Click(object sender, EventArgs e)
 {
  if (time.Hour == 9)
  {
   if (outputDevice == null)
   {
    outputDevice = new WaveOut();
    outputDevice.PlaybackStopped += OnPlaybackStopped;
   }
   if (audioFile == null)
   {
    audioFile = new AudioFileReader(@"C:\Windows\Media\Alarm09.wav");
    audioFile = new AudioFileReader(@"Sounds\3.mp3");
    outputDevice.Init(audioFile);
   }
   outputDevice.Play();
  }
 }

 private void btnStop_Click(object sender, EventArgs e)
 {
  outputDevice?.Stop();
 }

 private void OnPlaybackStopped(object sender, StoppedEventArgs args)
 {
  outputDevice.Dispose();
  outputDevice = null;
  audioFile.Dispose();
  audioFile = null;
 }
}
