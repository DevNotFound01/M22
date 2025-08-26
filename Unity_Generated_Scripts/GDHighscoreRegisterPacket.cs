// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDHighscoreRegisterPacket : IMessage<GDHighscoreRegisterPacket>
    {
        private static readonly MessageParser<GDHighscoreRegisterPacket> _parser = new MessageParser<GDHighscoreRegisterPacket>(() => new GDHighscoreRegisterPacket());
        
        public static MessageParser<GDHighscoreRegisterPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDHighscoreRegisterPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private int value_;
        public int Value
        {
            get { return value_; }
            set { value_ = value; }
        }

        private int dir_;
        public int Dir
        {
            get { return dir_; }
            set { dir_ = value; }
        }

        private Google.Protobuf.ByteString board_;
        public Google.Protobuf.ByteString Board
        {
            get { return board_; }
            set { board_ = value; }
        }

        public GDHighscoreRegisterPacket Clone() { return new GDHighscoreRegisterPacket(this); }

        public GDHighscoreRegisterPacket(GDHighscoreRegisterPacket other) : this()
        {
            pid_ = other.pid_;
            value_ = other.value_;
            dir_ = other.dir_;
            board_ = other.board_;
        }

        public override bool Equals(object other) { return Equals(other as GDHighscoreRegisterPacket); }
        
        public bool Equals(GDHighscoreRegisterPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDHighscoreRegisterPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
