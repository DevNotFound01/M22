// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDWeddingRequestPacket : IMessage<GDWeddingRequestPacket>
    {
        private static readonly MessageParser<GDWeddingRequestPacket> _parser = new MessageParser<GDWeddingRequestPacket>(() => new GDWeddingRequestPacket());
        
        public static MessageParser<GDWeddingRequestPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDWeddingRequestPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid1_;
        public uint Pid1
        {
            get { return pid1_; }
            set { pid1_ = value; }
        }

        private uint pid2_;
        public uint Pid2
        {
            get { return pid2_; }
            set { pid2_ = value; }
        }

        public GDWeddingRequestPacket Clone() { return new GDWeddingRequestPacket(this); }

        public GDWeddingRequestPacket(GDWeddingRequestPacket other) : this()
        {
            pid1_ = other.pid1_;
            pid2_ = other.pid2_;
        }

        public override bool Equals(object other) { return Equals(other as GDWeddingRequestPacket); }
        
        public bool Equals(GDWeddingRequestPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDWeddingRequestPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
