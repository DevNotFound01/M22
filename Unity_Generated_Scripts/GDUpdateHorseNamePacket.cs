// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDUpdateHorseNamePacket : IMessage<GDUpdateHorseNamePacket>
    {
        private static readonly MessageParser<GDUpdateHorseNamePacket> _parser = new MessageParser<GDUpdateHorseNamePacket>(() => new GDUpdateHorseNamePacket());
        
        public static MessageParser<GDUpdateHorseNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDUpdateHorseNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private Google.Protobuf.ByteString horse_name_;
        public Google.Protobuf.ByteString HorseName
        {
            get { return horse_name_; }
            set { horse_name_ = value; }
        }

        public GDUpdateHorseNamePacket Clone() { return new GDUpdateHorseNamePacket(this); }

        public GDUpdateHorseNamePacket(GDUpdateHorseNamePacket other) : this()
        {
            pid_ = other.pid_;
            horse_name_ = other.horse_name_;
        }

        public override bool Equals(object other) { return Equals(other as GDUpdateHorseNamePacket); }
        
        public bool Equals(GDUpdateHorseNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDUpdateHorseNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
