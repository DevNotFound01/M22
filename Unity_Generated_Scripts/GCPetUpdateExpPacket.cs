// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPetUpdateExpPacket : IMessage<GCPetUpdateExpPacket>
    {
        private static readonly MessageParser<GCPetUpdateExpPacket> _parser = new MessageParser<GCPetUpdateExpPacket>(() => new GCPetUpdateExpPacket());
        
        public static MessageParser<GCPetUpdateExpPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPetUpdateExpPacket() { OnConstruction(); }

        partial void OnConstruction();

        private long exp_;
        public long Exp
        {
            get { return exp_; }
            set { exp_ = value; }
        }

        public GCPetUpdateExpPacket Clone() { return new GCPetUpdateExpPacket(this); }

        public GCPetUpdateExpPacket(GCPetUpdateExpPacket other) : this()
        {
            exp_ = other.exp_;
        }

        public override bool Equals(object other) { return Equals(other as GCPetUpdateExpPacket); }
        
        public bool Equals(GCPetUpdateExpPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPetUpdateExpPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
