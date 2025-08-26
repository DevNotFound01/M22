// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPetEvolveResultPacket : IMessage<GCPetEvolveResultPacket>
    {
        private static readonly MessageParser<GCPetEvolveResultPacket> _parser = new MessageParser<GCPetEvolveResultPacket>(() => new GCPetEvolveResultPacket());
        
        public static MessageParser<GCPetEvolveResultPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPetEvolveResultPacket() { OnConstruction(); }

        partial void OnConstruction();

        private bool result_;
        public bool Result
        {
            get { return result_; }
            set { result_ = value; }
        }

        public GCPetEvolveResultPacket Clone() { return new GCPetEvolveResultPacket(this); }

        public GCPetEvolveResultPacket(GCPetEvolveResultPacket other) : this()
        {
            result_ = other.result_;
        }

        public override bool Equals(object other) { return Equals(other as GCPetEvolveResultPacket); }
        
        public bool Equals(GCPetEvolveResultPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPetEvolveResultPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
