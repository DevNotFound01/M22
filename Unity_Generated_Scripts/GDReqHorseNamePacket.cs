// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDReqHorseNamePacket : IMessage<GDReqHorseNamePacket>
    {
        private static readonly MessageParser<GDReqHorseNamePacket> _parser = new MessageParser<GDReqHorseNamePacket>(() => new GDReqHorseNamePacket());
        
        public static MessageParser<GDReqHorseNamePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDReqHorseNamePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public GDReqHorseNamePacket Clone() { return new GDReqHorseNamePacket(this); }

        public GDReqHorseNamePacket(GDReqHorseNamePacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as GDReqHorseNamePacket); }
        
        public bool Equals(GDReqHorseNamePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDReqHorseNamePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
